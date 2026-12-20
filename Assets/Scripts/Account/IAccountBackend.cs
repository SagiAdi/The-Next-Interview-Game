using System.Collections.Generic;
using System.Threading.Tasks;

// The server side of the account: sign up, sign in and the key/value storage of one player.
// The game talks to this interface only, so the tests use a fake one and need no network.
// The real one is UgsBackend (Unity Authentication + Unity Cloud Save).
public interface IAccountBackend
{
    // Throws AccountException with a message that is fit for the player.
    Task SignUpAsync(string username, string password);

    Task SignInAsync(string username, string password);

    void SignOut();

    Task<Dictionary<string, string>> LoadAsync(string[] keys);

    Task SaveAsync(Dictionary<string, string> data);
}

// An error that the player can read: wrong password, name already taken, no network, and so on.
public class AccountException : System.Exception
{
    public AccountException(string message) : base(message)
    {
    }
}
