using System;
using UnityEngine;

// Author: Salem
// Created: 29-11-2026
// Description: Sends item IDs between portals.

public static class PortalMessenger
{
    public static event Func<PortalItemType, bool> OnItemSent;

    public static bool SendItem(PortalItemType item)
    {
        return OnItemSent?.Invoke(item) ?? false;
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEvents()
    {
        OnItemSent = null;
    }
}
