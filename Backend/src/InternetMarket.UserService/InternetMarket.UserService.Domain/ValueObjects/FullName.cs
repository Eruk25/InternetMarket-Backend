namespace InternetMarket.UserService.Domain.ValueObjects
{
    public class FullName
    {
        public string FirstName { get; }
        public string LastName { get; }
        public FullName(string? firstName, string? lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Name is required");

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
        }

        public string GetShortName() => $"{FirstName} {LastName[0]}.";
        public override string ToString() => $"{FirstName} {LastName}";
    }
}
