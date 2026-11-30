
using UnityEngine;

// Author: Salem
// Created: 29-11-2026
// Description: Spawns the selected toolbox item.

public class ToolboxItemButton2D : MonoBehaviour
{
    [SerializeField] private Toolbox2D toolbox;
    [SerializeField] private GameObject itemPrefab;

    private void OnMouseDown()
    {
        if (toolbox != null)
            toolbox.SpawnItem(itemPrefab);
    }
}
