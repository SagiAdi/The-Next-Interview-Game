using UnityEngine;

// The words for the controls. A phone has no keyboard, so there the texts only talk about the buttons on the screen.
public static class Controls
{
    private const string PhoneHelp =
        "Move with the stick on the left. Tap Interact in front of a puzzle, a person or the job board.";

    private const string KeyboardHelp =
        "Move: arrow keys / WASD or the on-screen stick. Press E (or Interact) in front of a puzzle, a person or the job board.";

    public static string InteractLabel => Application.isMobilePlatform ? "Interact" : "Interact (E)";

    public static string PressInteract => Application.isMobilePlatform ? "tap Interact" : "press E";

    public static string MenuHelp => Application.isMobilePlatform ? PhoneHelp : KeyboardHelp;
}
