using HectorBravo.Gadgets.Core;

namespace HectorBravo.Gadgets.EtihadFlights;

public class EtihadSettings : BaseSettings
{
    public string LastName { get; set; } = "";        // set by the user at first login
    public string Email { get; set; } = "";
    public int RefreshMinutes { get; set; } = 5;        // fast: at least one flight has check-in open
    public int SlowRefreshMinutes { get; set; } = 60;   // slow: no flights, or all flights check-in closed / departed
    public bool UseFixtures { get; set; } = false;  // false = real web data; true = dev fixtures

    // Gmail OTP: reads the Etihad one-time password from the user's Gmail locally
    // (Gmail API with the padel-bot OAuth client). Credentials are copied from the
    // padel-bot config to %LOCALAPPDATA%\EtihadFlights\google-credentials.json;
    // consumed OTP message ids are tracked in otp-seen.json next to it so stale
    // codes are never returned. Needs a valid Google refresh_token (re-run
    // google-auth on the helper host and re-copy the file if it is revoked).
    public bool GmailOtpEnabled { get; set; } = true;
    public string GmailCredPath { get; set; } = "";   // empty → %LOCALAPPDATA%\EtihadFlights\google-credentials.json
}
