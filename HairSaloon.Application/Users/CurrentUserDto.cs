namespace HairSaloon.Application.Users;
public class CurrentUserDto
{
    public CurrentUserDto(string userId, string name, string emailAddress, string phoneNumber)
    {
        UserId = userId;
        Name = name;
        EmailAddress = emailAddress;
        PhoneNumber = phoneNumber;
    }
    public string UserId { get; set; }
    public string Name { get; set; }
    public string EmailAddress { get; set; }
    public string PhoneNumber { get; set; }
}
