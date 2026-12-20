using System;
using System.Threading.Tasks;

// The player's account in this session: nobody yet, a guest (nothing is saved), or a signed-in player (the profile is saved
// to the cloud after every round). It is owned by GameSession, so it survives scene changes.
//
// Names: 3 to 20 letters, digits, dots, dashes, underscores or @ (the rules of Unity Authentication).
// Passwords: 8 to 30 characters with a lower case letter, an upper case letter, a digit and a symbol (also Unity's rules).
// "Quick" mode: a player who leaves the password empty gets a fixed password that is written in the code. This is for playtests,
// where a name is enough (the course allows it). Anyone who knows a name can then log in as that player.
public class PlayerAccount
{
    public const string QuickPassword = "NextInterview-2026!";
    public const int MinNameLength = 3;
    public const int MaxNameLength = 20;
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 30;

    private readonly IAccountBackend backend;

    public PlayerAccount(IAccountBackend backend)
    {
        this.backend = backend;
    }

    public enum AccountState
    {
        SignedOut,
        Guest,
        SignedIn,
    }

    // Raised whenever the state, the profile or the save status changes.
    public event Action Changed;

    public AccountState State { get; private set; } = AccountState.SignedOut;

    public string Username { get; private set; } = "";

    public PlayerProfile Profile { get; private set; } = new PlayerProfile();

    // A short text for the screens: "Progress saved", "Saving...", and so on. Empty when there is nothing to say.
    public string SaveStatus { get; private set; } = "";

    public bool IsSignedIn => State == AccountState.SignedIn;

    // True when the player has decided how to play, so the menu does not ask again.
    public bool HasChosen => State != AccountState.SignedOut;

    public static string ValidateName(string name)
    {
        if (string.IsNullOrEmpty(name) || name.Length < MinNameLength || name.Length > MaxNameLength)
        {
            return "The name needs " + MinNameLength + " to " + MaxNameLength + " characters.";
        }

        foreach (char c in name)
        {
            bool fine = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '-' || c == '_' || c == '@';
            if (!fine)
            {
                return "Use only English letters, digits and . - _ @ in the name.";
            }
        }

        return "";
    }

    // An empty password means quick mode, and is fine. A password that was typed has to follow the rules of Unity.
    public static string ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return "";
        }

        bool lower = false;
        bool upper = false;
        bool digit = false;
        bool symbol = false;
        foreach (char c in password)
        {
            if (c >= 'a' && c <= 'z') lower = true;
            else if (c >= 'A' && c <= 'Z') upper = true;
            else if (c >= '0' && c <= '9') digit = true;
            else symbol = true;
        }

        if (password.Length < MinPasswordLength || password.Length > MaxPasswordLength || !lower || !upper || !digit || !symbol)
        {
            return "A password needs " + MinPasswordLength + " to " + MaxPasswordLength + " characters with a small letter, a capital letter, a digit and a symbol. Or leave it empty to play with the name only.";
        }

        return "";
    }

    // Returns an empty text when it worked, and otherwise the reason to show to the player.
    public Task<string> SignUpAsync(string name, string password)
    {
        return EnterAsync(name, password, true);
    }

    public Task<string> SignInAsync(string name, string password)
    {
        return EnterAsync(name, password, false);
    }

    public void PlayAsGuest()
    {
        State = AccountState.Guest;
        Username = "";
        Profile = new PlayerProfile();
        SaveStatus = "Playing as a guest: progress is not saved.";
        Changed?.Invoke();
    }

    public void SignOut()
    {
        if (State == AccountState.SignedIn)
        {
            backend.SignOut();
        }

        State = AccountState.SignedOut;
        Username = "";
        Profile = new PlayerProfile();
        SaveStatus = "";
        Changed?.Invoke();
    }

    // Adds the finished round to the profile and saves it. It never throws: a failed save only changes SaveStatus,
    // and the game goes on. A guest and a player who is signed out are not saved.
    public async Task RecordRoundAsync(RoundSummary round)
    {
        if (State != AccountState.SignedIn)
        {
            return;
        }

        Profile.Record(round);
        SaveStatus = "Saving your progress...";
        Changed?.Invoke();
        try
        {
            await backend.SaveAsync(Profile.ToData());
            SaveStatus = "Progress saved to your account.";
        }
        catch (Exception ex)
        {
            SaveStatus = "Could not save: " + (ex is AccountException ? ex.Message : "no connection.");
        }

        Changed?.Invoke();
    }

    private async Task<string> EnterAsync(string name, string password, bool signUp)
    {
        name = (name ?? "").Trim();
        string problem = ValidateName(name);
        if (problem.Length == 0)
        {
            problem = ValidatePassword(password);
        }

        if (problem.Length > 0)
        {
            return problem;
        }

        string used = string.IsNullOrEmpty(password) ? QuickPassword : password;
        try
        {
            if (signUp)
            {
                await backend.SignUpAsync(name, used);
            }
            else
            {
                await backend.SignInAsync(name, used);
            }

            PlayerProfile profile;
            try
            {
                profile = await LoadProfileAsync(name);
            }
            catch (AccountException)
            {
                // Saving an empty profile over the real one would erase the progress, so the login is cancelled.
                backend.SignOut();
                return "Logged in, but your saved progress could not be loaded. Try again in a moment.";
            }

            profile.Touch(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"));
            Profile = profile;
            Username = name;
            State = AccountState.SignedIn;
            SaveStatus = "";
            Changed?.Invoke();

            // The login is saved too (the last time the player was seen), but a failure here must not stop the login.
            try
            {
                await backend.SaveAsync(Profile.ToData());
            }
            catch (AccountException)
            {
            }

            return "";
        }
        catch (AccountException ex)
        {
            return ex.Message;
        }
    }

    private async Task<PlayerProfile> LoadProfileAsync(string name)
    {
        var data = await backend.LoadAsync(PlayerProfile.KeysToLoad(LevelCountToLoad));
        return PlayerProfile.FromData(name, data);
    }

    // The levels whose best salary and wins are loaded. The game has four levels; a few more are allowed for later.
    private const int LevelCountToLoad = 8;
}
