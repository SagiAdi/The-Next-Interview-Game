using System.Collections.Generic;
using UnityEngine;

// Puts the people of the level into the city, each one on one of the 'c' squares of the map. The squares are picked
// at random, once per round: when the player comes back from an interview the people who are still there stand in the same
// places, and the people he already talked to are gone.
public class ContactPlacer : MonoBehaviour
{
    // The contacts that were created, so the level builder can count them.
    public List<ContactNPC> Placed { get; } = new List<ContactNPC>();

    public void Place(LevelLayout layout, ContactProfile[] contacts, GameObject[] prefabs, ContactChannel channel)
    {
        if (contacts == null || contacts.Length == 0 || prefabs == null || prefabs.Length == 0)
        {
            return;
        }

        GameSession session = GameSession.Instance;
        List<Cell> free = layout.CellsOf(LevelLayout.ContactZone);
        if (free.Count < contacts.Length)
        {
            Debug.LogError("The map has " + free.Count + " places for contacts, but the level has " + contacts.Length + " contacts.");
        }

        // The places that were already given to people of this round are taken.
        foreach (ContactProfile profile in contacts)
        {
            if (session.TryGetContactSpot(profile, out Cell taken))
            {
                free.Remove(taken);
            }
        }

        for (int i = 0; i < contacts.Length; i++)
        {
            ContactProfile profile = contacts[i];
            if (session.HasMet(profile))
            {
                continue;
            }

            if (!session.TryGetContactSpot(profile, out Cell spot))
            {
                if (free.Count == 0)
                {
                    continue;
                }

                int pick = Random.Range(0, free.Count);
                spot = free[pick];
                free.RemoveAt(pick);
                session.SetContactSpot(profile, spot);
            }

            GameObject created = Instantiate(prefabs[i % prefabs.Length], layout.CellCenter(spot), Quaternion.identity, transform);
            ContactNPC person = created.GetComponent<ContactNPC>();
            person.Setup(profile, channel);
            Placed.Add(person);
        }
    }
}
