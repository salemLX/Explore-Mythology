using UnityEngine;

// Author: Salem
// Created: 29-11-2026
// Description: Transfers 2D items through the portal.

public class Portal2D : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PortalItem2D item =
            other.GetComponentInParent<PortalItem2D>();

        if (item == null || item.IsTransferred)
            return;

        // Send only the item ID.
        bool transferred =
            PortalMessenger.SendItem(item.ItemType);

        if (!transferred)
        {
            Debug.LogWarning(
                "No portal received: " + item.ItemType
            );

            return;
        }

        item.MarkTransferred();

        Debug.Log("Transferred: " + item.ItemType);

        // Remove the original 2D object.
        Destroy(item.gameObject);
    }
}
