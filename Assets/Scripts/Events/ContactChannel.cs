using UnityEngine;

// Raised by a contact in the city when the player talks to him. The contact panel (UI) listens.
// The level builder makes one at runtime, so no asset is needed.
public class ContactChannel : EventChannel<ContactNPC>
{
}
