using UnityEngine;

// Author: Salem
// Created: 29-11-2026
// Description: Serializable class for pairing portal item types with their corresponding 3D prefabs.


[System.Serializable]
public class PortalItemEntry
{
    public PortalItemType itemType;
    public GameObject prefab;
}
