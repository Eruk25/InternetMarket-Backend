using System.Security.Cryptography.X509Certificates;

namespace InternetMarket.UserService.Domain.ValueObjects
{
    public class FullName
    {
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public FullName(string? firstName, string? lastName)
        {
            var normalizedFirstName = string.IsNullOrWhiteSpace(firstName) ? null : firstName.Trim();
            var normalizedLastName = string.IsNullOrWhiteSpace(lastName) ? null : lastName.Trim();

            if (normalizedFirstName is null && normalizedLastName is null)
                throw new ArgumentException("At least first name or last name is required.");

            FirstName = normalizedFirstName;
            LastName = normalizedLastName;
        }

        public string GetShortName() => (FirstName, LastName) switch
        {
            (not null, not null) => $"{FirstName} {LastName[0]}.",
            (not null, null) => FirstName,
            (null, not null) => LastName,
            _ => string.Empty
        };
        public override string ToString() => $"{FirstName} {LastName}";
    }
}
