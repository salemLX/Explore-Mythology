using UnityEngine;

// Author: Salem
// Created: 29-11-2026
// Description: Receives item IDs and spawns,their matching 3D prefabs.

public class Portal3D : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;

    [Header("Portal Items")]
    [SerializeField] private PortalItemEntry[] itemPrefabs;

    private void OnEnable()
    {
        PortalMessenger.OnItemSent += ReceiveItem;
    }

    private void OnDisable()
    {
        PortalMessenger.OnItemSent -= ReceiveItem;
    }

    private bool ReceiveItem(PortalItemType item)
    {
        if (spawnPoint == null)
            return false;

        foreach (PortalItemEntry entry in itemPrefabs)
        {
            if (entry.itemType != item ||
                entry.prefab == null)
                continue;

            Instantiate(
                entry.prefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

            Debug.Log("Spawned: " + item);

            return true;
        }

        return false;
    }
}
