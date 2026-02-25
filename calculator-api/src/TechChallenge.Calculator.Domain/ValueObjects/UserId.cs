namespace TechChallenge.Calculator.Domain.ValueObjects
{
    public record UserId
    {
        public string Value { get; }

        private static readonly HashSet<string> ValidUsers = new(StringComparer.OrdinalIgnoreCase)
        {
            "alpha", "betta", "gamma", "delta",
            "epsilon", "zeta", "eta", "theta"
        };

        public UserId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("User ID cannot be empty", nameof(value));

            Value = value.ToLowerInvariant();
        }

        public void EnsureValid()
        {
            if (!ValidUsers.Contains(Value))
                throw new ArgumentException($"User '{Value}' is not valid");
        }
    }
}
