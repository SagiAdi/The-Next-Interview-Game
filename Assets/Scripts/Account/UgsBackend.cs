using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using Unity.Services.Core;
using UnityEngine;

// The real backend: Unity Gaming Services. It follows the code of the course (test-cloud-save):
// UnityServices.InitializeAsync, then AuthenticationService.SignUp/SignInWithUsernamePasswordAsync,
// then CloudSaveService.Data.Player.SaveAsync / LoadAsync.
// The services are started on the first use, so a game that is played as a guest never touches the network.
public class UgsBackend : IAccountBackend
{
    private bool initialized;

    public async Task SignUpAsync(string username, string password)
    {
        await Run(async () =>
        {
            await EnsureInitialized();
            LeaveCurrentAccount();
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
        });
    }

    public async Task SignInAsync(string username, string password)
    {
        await Run(async () =>
        {
            await EnsureInitialized();
            LeaveCurrentAccount();
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
        });
    }

    public void SignOut()
    {
        if (initialized && AuthenticationService.Instance.IsSignedIn)
        {
            AuthenticationService.Instance.SignOut();
        }
    }

    public async Task<Dictionary<string, string>> LoadAsync(string[] keys)
    {
        var result = new Dictionary<string, string>();
        await Run(async () =>
        {
            Dictionary<string, Item> loaded = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string>(keys));
            foreach (KeyValuePair<string, Item> pair in loaded)
            {
                result[pair.Key] = pair.Value.Value.GetAs<string>();
            }
        });
        return result;
    }

    public async Task SaveAsync(Dictionary<string, string> data)
    {
        var values = new Dictionary<string, object>();
        foreach (KeyValuePair<string, string> pair in data)
        {
            values[pair.Key] = pair.Value;
        }

        await Run(async () => { await CloudSaveService.Instance.Data.Player.SaveAsync(values); });
    }

    private async Task EnsureInitialized()
    {
        if (!initialized || UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
            initialized = true;
        }
    }

    // A session that was left open by an earlier sign in (for example after a scene reload) is closed first.
    private static void LeaveCurrentAccount()
    {
        if (AuthenticationService.Instance.IsSignedIn)
        {
            AuthenticationService.Instance.SignOut();
        }
    }

    // Turns every kind of failure of the services into an AccountException with a short text.
    private static async Task Run(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (AuthenticationException ex)
        {
            Debug.LogWarning("Authentication failed: " + ex.Message);
            throw new AccountException(Friendly(ex.Message));
        }
        catch (RequestFailedException ex)
        {
            Debug.LogWarning("Request failed: " + ex.Message);
            throw new AccountException(Friendly(ex.Message));
        }
        catch (Exception ex) when (!(ex is AccountException))
        {
            Debug.LogWarning("The cloud is not available: " + ex.Message);
            throw new AccountException("The cloud is not reachable. Check the internet, or play as a guest.");
        }
    }

    private static string Friendly(string message)
    {
        string text = message ?? "";
        if (text.IndexOf("already exists", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("ENTITY_EXISTS", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "This name is taken. Pick another name, or log in if it is yours.";
        }

        if (text.IndexOf("invalid username or password", StringComparison.OrdinalIgnoreCase) >= 0
            || text.IndexOf("INVALID_CREDENTIALS", StringComparison.OrdinalIgnoreCase) >= 0
            || text.IndexOf("WRONG_USERNAME_PASSWORD", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "Wrong name or password.";
        }

        return text.Length > 120 ? text.Substring(0, 120) + "..." : text;
    }
}
