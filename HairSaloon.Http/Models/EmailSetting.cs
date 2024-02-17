namespace HairSaloon.Http.Models;
public class EmailSetting
{
    public string From { get; init; }
    public string Password { get; init; }
    public string Host { get; init; }
    public int Port { get; init; }
    public bool EnableSsl { get; init; }
}
