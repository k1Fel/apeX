namespace api.Exceptions
{
    /// <summary>Сутність не знайдено → 404</summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    /// <summary>Порушення бізнес-правила → 409</summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
