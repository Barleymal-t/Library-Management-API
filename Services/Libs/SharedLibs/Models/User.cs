using helpers;

namespace SharedLibs.Models;

public class User : AddUserRequest
{
    public Guid Id { get; set; }

    public bool Active => MembershipExpiryDate >= DateTime.Now;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

public class AddUserRequest
{
    public string Name { get; set; }

    public string Email { get; set; }

    private string _msisdn;

    public string Msisdn
    {
        get => _msisdn;
        set => _msisdn = Utility.FormatNumber12Digits(value);
    }

    private DateTime _membershipStartDate;
    private DateTime _membershipExpiryDate;

    public DateTime MembershipStartDate
    {
        get => _membershipStartDate;
        set => _membershipStartDate = DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }

    public DateTime MembershipExpiryDate
    {
        get => _membershipExpiryDate;
        set => _membershipExpiryDate = DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }

    public string GhanaCardNumber { get; set; }

    public string Role { get; set; } = "Member";
}

public class UpdateUserRequest : AddUserRequest
{
    public Guid Id { get; set; }
}

public class BorrowerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Msisdn { get; set; }
    public DateTimeOffset MembershipStartDate { get; set; }
    public DateTimeOffset MembershipExpiryDate { get; set; }
    public string GhanaCardNumber { get; set; }
    public DateTimeOffset BorrowDate { get; set; }
    public DateTimeOffset DueDate { get; set; }
}