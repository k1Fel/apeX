using api.Data;
using api.DTO;
using api.Enums;
using api.Exceptions;
using api.Mappers;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface IAccountService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<TokenPairDto> RefreshAsync(string refreshToken);
        Task RevokeAsync(string refreshToken);
        Task<AccountResponseDto> GetByIdAsync(int id);
        Task<List<AccountResponseDto>> GetAllAsync();
        Task<AccountResponseDto> UpdateRoleAsync(int currentUserId, int id, string role);
        Task DeleteAsync(int currentUserId, int id);
        Task<int?> GetCustomerIdAsync(int accountId);
    }

    public class AccountService : IAccountService
    {
        private const int RefreshDays = 30;
        private readonly ApplicationDbContext _db;
        private readonly IJwtService _jwt;

        public AccountService(ApplicationDbContext db, IJwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        // Реєстрація створює Account (role=customer) + пов'язаний Customer
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            if (await _db.Accounts.AnyAsync(a => a.Email == email || a.UserName == dto.UserName))
                throw new BusinessRuleException("Користувач з таким ім'ям або email вже існує");

            await using var tx = await _db.Database.BeginTransactionAsync();

            var account = new Account
            {
                Email = email,
                UserName = dto.UserName.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = Roles.Customer
            };
            _db.Accounts.Add(account);
            await _db.SaveChangesAsync();

            // Якщо менеджер уже заводив клієнта з цим телефоном — прив'язуємо акаунт до нього
            var phone = dto.Phone.Trim();
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
            if (customer is { AccountId: not null })
                throw new BusinessRuleException("Клієнт з таким телефоном вже має акаунт");
            if (customer == null)
            {
                customer = new Customer { FullName = dto.FullName.Trim(), Phone = phone, Email = email };
                _db.Customers.Add(customer);
            }
            customer.AccountId = account.Id;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return await IssueTokensAsync(account);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var account = await _db.Accounts.FirstOrDefaultAsync(a => a.Email == email);
            if (account == null || !BCrypt.Net.BCrypt.Verify(dto.Password, account.PasswordHash))
                throw new UnauthorizedAccessException("Невірний email або пароль");
            return await IssueTokensAsync(account);
        }

        public async Task<TokenPairDto> RefreshAsync(string refreshToken)
        {
            var token = await _db.RefreshTokens.Include(r => r.Account)
                .FirstOrDefaultAsync(r => r.Token == refreshToken && !r.IsRevoked && r.ExpiresAt > DateTime.UtcNow)
                ?? throw new UnauthorizedAccessException("Невалідний або прострочений refresh token");

            token.IsRevoked = true;
            var newToken = NewRefreshToken(token.AccountId);
            _db.RefreshTokens.Add(newToken);
            await _db.SaveChangesAsync();

            return new TokenPairDto(_jwt.GenerateToken(token.Account!), newToken.Token);
        }

        public async Task RevokeAsync(string refreshToken)
        {
            var token = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == refreshToken);
            if (token == null) return;
            token.IsRevoked = true;
            await _db.SaveChangesAsync();
        }

        public async Task<AccountResponseDto> GetByIdAsync(int id) =>
            (await _db.Accounts.FindAsync(id) ?? throw new NotFoundException("Акаунт не знайдено")).ToDto();

        public async Task<List<AccountResponseDto>> GetAllAsync() =>
            await _db.Accounts.AsNoTracking().OrderBy(a => a.Id)
                .Select(a => new AccountResponseDto(a.Id, a.UserName, a.Email, a.Role)).ToListAsync();

        public async Task<AccountResponseDto> UpdateRoleAsync(int currentUserId, int id, string role)
        {
            if (currentUserId == id) throw new BusinessRuleException("Не можна змінити власну роль");
            var account = await _db.Accounts.FindAsync(id) ?? throw new NotFoundException("Акаунт не знайдено");
            account.Role = role;
            await _db.SaveChangesAsync();
            return account.ToDto();
        }

        public async Task DeleteAsync(int currentUserId, int id)
        {
            if (currentUserId == id) throw new BusinessRuleException("Не можна видалити власний акаунт");
            var account = await _db.Accounts.FindAsync(id) ?? throw new NotFoundException("Акаунт не знайдено");
            _db.Accounts.Remove(account);
            await _db.SaveChangesAsync();
        }

        public async Task<int?> GetCustomerIdAsync(int accountId) =>
            await _db.Customers.Where(c => c.AccountId == accountId).Select(c => (int?)c.Id).FirstOrDefaultAsync();

        private async Task<AuthResponseDto> IssueTokensAsync(Account account)
        {
            // Відкликаємо попередні refresh-токени
            await _db.RefreshTokens.Where(r => r.AccountId == account.Id && !r.IsRevoked)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.IsRevoked, true));

            var refresh = NewRefreshToken(account.Id);
            _db.RefreshTokens.Add(refresh);
            await _db.SaveChangesAsync();

            return new AuthResponseDto(_jwt.GenerateToken(account), refresh.Token, account.ToDto());
        }

        private RefreshToken NewRefreshToken(int accountId) => new()
        {
            Token = _jwt.GenerateRefreshToken(),
            AccountId = accountId,
            ExpiresAt = DateTime.UtcNow.AddDays(RefreshDays)
        };
    }
}
