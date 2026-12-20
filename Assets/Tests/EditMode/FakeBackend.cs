using System.Collections.Generic;
using System.Threading.Tasks;

// A backend that lives in memory: several "players" with a password and saved data, and switches to make it fail.
// It lets the tests of the account run without any network.
public class FakeBackend : IAccountBackend
{
    private readonly Dictionary<string, string> passwords = new Dictionary<string, string>();
    private readonly Dictionary<string, Dictionary<string, string>> saved = new Dictionary<string, Dictionary<string, string>>();
    private string current;

    public bool FailSave { get; set; }

    public bool FailLoad { get; set; }

    public int SaveCount { get; private set; }

    public bool IsSignedIn => current != null;

    public Dictionary<string, string> SavedFor(string username)
    {
        return saved.TryGetValue(username, out var data) ? data : new Dictionary<string, string>();
    }

    public Task SignUpAsync(string username, string password)
    {
        if (passwords.ContainsKey(username))
        {
            throw new AccountException("This name is taken. Pick another name, or log in if it is yours.");
        }

        passwords[username] = password;
        saved[username] = new Dictionary<string, string>();
        current = username;
        return Task.CompletedTask;
    }

    public Task SignInAsync(string username, string password)
    {
        if (!passwords.TryGetValue(username, out string expected) || expected != password)
        {
            throw new AccountException("Wrong name or password.");
        }

        current = username;
        return Task.CompletedTask;
    }

    public void SignOut()
    {
        current = null;
    }

    public Task<Dictionary<string, string>> LoadAsync(string[] keys)
    {
        if (FailLoad)
        {
            throw new AccountException("no network");
        }

        var result = new Dictionary<string, string>();
        foreach (string key in keys)
        {
            if (SavedFor(current).TryGetValue(key, out string value))
            {
                result[key] = value;
            }
        }

        return Task.FromResult(result);
    }

    public Task SaveAsync(Dictionary<string, string> data)
    {
        if (FailSave)
        {
            throw new AccountException("no network");
        }

        SaveCount++;
        foreach (var pair in data)
        {
            saved[current][pair.Key] = pair.Value;
        }

        return Task.CompletedTask;
    }
}
