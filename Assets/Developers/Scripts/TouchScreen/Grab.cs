using UnityEngine;
using UnityEngine.InputSystem;

// Author: Thay
// Created: 27-11-2026
// Description: Physics-based object grabbing.

// Modified by: Salem (28-11-2026)
// Added TargetJoint2D physics and momentum.

// Modified by: Salem (01-12-2026)
// Added multi-touch support and independent pointer ownership.

[RequireComponent(typeof(Rigidbody2D))]
public class Grab : MonoBehaviour, IGrabbable
{
    [Header("References")]
    [SerializeField] private Camera arenaCamera;

    [Header("Grab Physics")]
    [SerializeField] private float maxGrabForce = 1000f;
    [SerializeField] private float springFrequency = 5f;

    [SerializeField, Range(0f, 1f)]
    private float dampingRatio = 0.7f;

    private TargetJoint2D grabJoint;

    private const int NoPointer = int.MinValue;
    private const int MousePointer = -1;

    private int activePointer = NoPointer;

    public bool TryGrab(Vector2 worldPosition, int pointerId)
    {
        if (arenaCamera == null || grabJoint != null ||
            !isActiveAndEnabled)
            return false;

        grabJoint = gameObject.AddComponent<TargetJoint2D>();

        grabJoint.autoConfigureTarget = false;
        grabJoint.anchor =
            transform.InverseTransformPoint(worldPosition);

        grabJoint.target = worldPosition;
        grabJoint.maxForce = maxGrabForce;
        grabJoint.frequency = springFrequency;
        grabJoint.dampingRatio = dampingRatio;

        activePointer = pointerId;

        return true;
    }

    public void MoveGrab(Vector2 worldPosition, int pointerId)
    {
        if (grabJoint == null || activePointer != pointerId)
            return;

        grabJoint.target = worldPosition;
    }

    public void ReleaseGrab(int pointerId)
    {
        if (activePointer != pointerId)
            return;

        UnGrab();
    }

    // Keep the existing IGrabbable interface.
    void IGrabbable.Grab()
    {
        if (arenaCamera == null || Mouse.current == null)
            return;

        Vector2 screenPosition =
            Mouse.current.position.ReadValue();

        Vector2 worldPosition = ScreenToWorld(screenPosition);

        TryGrab(worldPosition, MousePointer);
    }

    public void UnGrab()
    {
        if (grabJoint != null)
            Destroy(grabJoint);

        grabJoint = null;
        activePointer = NoPointer;
    }

    private Vector2 ScreenToWorld(Vector2 screenPosition)
    {
        Ray ray = arenaCamera.ScreenPointToRay(screenPosition);

        Plane plane = new Plane(Vector3.forward, Vector3.zero);

        if (plane.Raycast(ray, out float distance))
            return ray.GetPoint(distance);

        return transform.position;
    }

    public void SetArenaCamera(Camera camera)
    {
        arenaCamera = camera;
    }

    private void OnDisable()
    {
        UnGrab();
    }
}
