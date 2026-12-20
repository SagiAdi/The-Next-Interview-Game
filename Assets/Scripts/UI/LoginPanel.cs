using System;
using UnityEngine;
using UnityEngine.UI;

// The login window of the menu: a name, a password, and three ways to go on: log in, register, or play as a guest.
// A password is optional: a player who leaves it empty plays with the name only (see PlayerAccount.QuickPassword).
// The window talks to the PlayerAccount and only shows what it returns.
public class LoginPanel : MonoBehaviour
{
    private static readonly Color ErrorColor = new Color(1f, 0.55f, 0.5f);
    private static readonly Color InfoColor = new Color(0.85f, 0.9f, 1f);

    private InputField nameField;
    private InputField passwordField;
    private Text statusText;
    private PlayerAccount account;
    private Action done;
    private bool busy;

    // Builds the window on top of the given canvas. done is called after the player is signed in or has chosen to play as a guest.
    public static LoginPanel Create(Transform canvas, PlayerAccount account, Action done)
    {
        RectTransform root = UIBuilder.CreatePanel(canvas, new Color(0.05f, 0.07f, 0.12f, 1f), new Vector2(4000, 4000), Vector2.zero, "Login");
        var panel = root.gameObject.AddComponent<LoginPanel>();
        panel.account = account;
        panel.done = done;
        panel.Build(root);
        return panel;
    }

    private void Build(Transform t)
    {
        UIBuilder.CreateText(t, "Who is playing?", 80, new Vector2(0, 380), new Vector2(1500, 120));
        UIBuilder.CreateText(
            t, "Log in to keep your progress and your best results. New here? Pick a name and press Register.\nA password is optional: leave it empty to play with the name only.",
            30, new Vector2(0, 270), new Vector2(1500, 110));

        nameField = UIBuilder.CreateLineField(t, "Name (3-20 English letters or digits)", new Vector2(0, 130), new Vector2(900, 90), false);
        passwordField = UIBuilder.CreateLineField(t, "Password (optional)", new Vector2(0, 20), new Vector2(900, 90), true);

        UIBuilder.CreateButton(t, "Log in", new Vector2(-230, -120), new Vector2(420, 100), () => Enter(false));
        UIBuilder.CreateButton(t, "Register", new Vector2(230, -120), new Vector2(420, 100), () => Enter(true));
        statusText = UIBuilder.CreateText(t, "", 32, new Vector2(0, -240), new Vector2(1500, 90));
        UIBuilder.CreateButton(t, "Play as a guest (progress is not saved)", new Vector2(0, -380), new Vector2(900, 90), PlayAsGuest);
    }

    private async void Enter(bool register)
    {
        if (busy)
        {
            return;
        }

        busy = true;
        Show(register ? "Registering..." : "Logging in...", InfoColor);
        string problem = register
            ? await account.SignUpAsync(nameField.text, passwordField.text)
            : await account.SignInAsync(nameField.text, passwordField.text);
        busy = false;

        if (this == null)
        {
            return;
        }

        if (problem.Length == 0)
        {
            done?.Invoke();
        }
        else
        {
            Show(problem, ErrorColor);
        }
    }

    private void PlayAsGuest()
    {
        if (busy)
        {
            return;
        }

        account.PlayAsGuest();
        done?.Invoke();
    }

    private void Show(string text, Color color)
    {
        statusText.text = text;
        statusText.color = color;
    }
}
