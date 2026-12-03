using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

// Author: Salem
// Created: 01-12-2026
// Description: Handles independent multi-touch grabbing
// for the 2D arena.

public class MultiTouchGrabInput : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera arenaCamera;

    [Header("Detection")]
    [SerializeField] private LayerMask grabbableLayers;

    private readonly Dictionary<int, Grab> activeGrabs = new();

    private const int MousePointer = -1;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        foreach (var entry in activeGrabs)
        {
            if (entry.Value != null)
                entry.Value.ReleaseGrab(entry.Key);
        }

        activeGrabs.Clear();

        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        if (arenaCamera == null)
            return;

        HandleTouches();

        // Mouse support for testing in the Editor.
        if (Touch.activeTouches.Count == 0)
            HandleMouse();
    }

    private void HandleTouches()
    {
        foreach (Touch touch in Touch.activeTouches)
        {
            int id = touch.touchId;

            // Check the correct screen in Windows builds.
#if !UNITY_EDITOR
            if (touch.displayIndex != arenaCamera.targetDisplay)
                continue;
#endif

            Vector2 screenPosition = touch.screenPosition;

            if (touch.began)
            {
                BeginGrab(id, screenPosition);
            }
            else if (touch.ended)
            {
                EndGrab(id);
            }
            else
            {
                UpdateGrab(id, screenPosition);
            }
        }
    }

    private void HandleMouse()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        Vector2 screenPosition = mouse.position.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame)
            BeginGrab(MousePointer, screenPosition);

        if (mouse.leftButton.isPressed)
            UpdateGrab(MousePointer, screenPosition);

        if (mouse.leftButton.wasReleasedThisFrame)
            EndGrab(MousePointer);
    }

    private void BeginGrab(int id, Vector2 screenPosition)
    {
        if (activeGrabs.ContainsKey(id))
            return;

        if (!TryGetWorldPosition(screenPosition, out Vector2 world))
            return;

        // Handle toolbox interactions before grabbing objects.
        if (TryHandleToolbox(world))
            return;

        Collider2D hit = Physics2D.OverlapPoint(
            world,
            grabbableLayers
        );

        if (hit == null)
            return;

        Grab grabbable = hit.GetComponentInParent<Grab>();

        if (grabbable == null)
            return;

        grabbable.SetArenaCamera(arenaCamera);

        if (grabbable.TryGrab(world, id))
        {
            activeGrabs.Add(id, grabbable);

            Debug.Log("Grab started by pointer: " + id);
        }
    }

    private void UpdateGrab(int id, Vector2 screenPosition)
    {
        if (!activeGrabs.TryGetValue(id, out Grab grabbed))
            return;

        if (grabbed == null)
        {
            activeGrabs.Remove(id);
            return;
        }

        if (TryGetWorldPosition(screenPosition, out Vector2 world))
            grabbed.MoveGrab(world, id);
    }

    private void EndGrab(int id)
    {
        if (!activeGrabs.TryGetValue(id, out Grab grabbed))
            return;

        if (grabbed != null)
            grabbed.ReleaseGrab(id);

        activeGrabs.Remove(id);
    }

    private bool TryGetWorldPosition(
        Vector2 screenPosition,
        out Vector2 worldPosition)
    {
        worldPosition = default;

        Ray ray = arenaCamera.ScreenPointToRay(screenPosition);

        Plane plane = new Plane(Vector3.forward, Vector3.zero);

        if (!plane.Raycast(ray, out float distance))
            return false;

        worldPosition = ray.GetPoint(distance);

        return true;
    }

    private bool TryHandleToolbox(Vector2 worldPosition)
    {
        Collider2D[] hits =
            Physics2D.OverlapPointAll(worldPosition);

        // Prioritize item buttons.
        foreach (Collider2D hit in hits)
        {
            ToolboxItemButton2D button =
                hit.GetComponentInParent<ToolboxItemButton2D>();

            if (button == null || !button.isActiveAndEnabled)
                continue;

            button.SelectItem();
            return true;
        }

        // Check whether the player touched the bag.
        foreach (Collider2D hit in hits)
        {
            Toolbox2D toolbox = hit.GetComponent<Toolbox2D>();

            if (toolbox == null || !toolbox.isActiveAndEnabled)
                continue;

            toolbox.ToggleToolbox();
            return true;
        }

        return false;
    }

}
