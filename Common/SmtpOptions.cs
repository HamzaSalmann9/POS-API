namespace POS.Api.Common;

// Bound from the "Smtp" section of appsettings.json. Deliberately NOT stored in the
// Settings DB table — that table is readable via an anonymous API endpoint (the
// public receipt page needs shop name/tax rate), so credentials can't live there.
public class SmtpOptions
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = true;
}
