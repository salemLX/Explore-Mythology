using UnityEngine;

// Author: Salem
// Created: 29-11-2026
// Description: Identifies items that can enter the portal.

public class PortalItem2D : MonoBehaviour
{
    [SerializeField] private PortalItemType itemType;

    public PortalItemType ItemType => itemType;

    public bool IsTransferred { get; private set; }

    public void MarkTransferred()
    {
        IsTransferred = true;
    }
}
