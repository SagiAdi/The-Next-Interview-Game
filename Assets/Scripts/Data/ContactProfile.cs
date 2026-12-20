using System;
using UnityEngine;

// A person that hides somewhere in the city. Talking to them is a choice: it costs round time,
// and in return it adds points to the score of every interview that comes after it.
// The profiles are listed on the LevelData asset, so every level has its own people.
[Serializable]
public class ContactProfile
{
    public string personName = "Dana Levi";
    public string role = "Junior Designer";
    public string company = "Pixel Forge";

    [Min(0f), Tooltip("Seconds of the round clock that the conversation costs.")]
    public float timeCostSeconds = 5f;

    [Min(1), Tooltip("Points that are added to the score of every interview after the conversation, until the round ends.")]
    public int interviewBonus = 3;

    [TextArea, Tooltip("What the person says.")]
    public string line = "";

    // For example: "Junior Designer at Pixel Forge".
    public string Title => role + " at " + company;
}
