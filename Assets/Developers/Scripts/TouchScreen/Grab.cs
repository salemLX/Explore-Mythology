using UnityEngine;

// Author: Thay
// Created: 27-11-2026
// Description: Physics-based object grabbing.
// DONT FORGET TO ADD AN AUTHOR AND DATE WHEN YOU MAKE A SCRIPT NEXT TIME! >:/

// Modified by: Salem (28-11-2026)
// Replaced direct Transform movement with TargetJoint2D. Objects now react to physics, retain momentum,and can be dragged using spring forces.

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

    void IGrabbable.Grab()
    {
        if (arenaCamera == null || grabJoint != null)
            return;

        Vector2 mousePosition = GetMouseWorldPosition();

        grabJoint = gameObject.AddComponent<TargetJoint2D>();

        grabJoint.autoConfigureTarget = false;
        grabJoint.anchor =
            transform.InverseTransformPoint(mousePosition);

        grabJoint.target = mousePosition;
        grabJoint.maxForce = maxGrabForce;
        grabJoint.frequency = springFrequency;
        grabJoint.dampingRatio = dampingRatio;
    }

    public void UnGrab()
    {
        if (grabJoint == null)
            return;

        Destroy(grabJoint);
        grabJoint = null;
    }

    private void Update()
    {
        if (grabJoint != null)
        {
            grabJoint.target = GetMouseWorldPosition();
        }
    }

    private Vector2 GetMouseWorldPosition()
    {
        Vector3 mouse = Input.mousePosition;

        mouse.z = Mathf.Abs(
            arenaCamera.transform.position.z -
            transform.position.z
        );

        return arenaCamera.ScreenToWorldPoint(mouse);
    }

    public void SetArenaCamera(Camera camera)
    {
        arenaCamera = camera;
    }


    private void OnMouseDown()
    {
        ((IGrabbable)this).Grab();
    }

    private void OnMouseUp()
    {
        UnGrab();
    }

    private void OnDisable()
    {
        UnGrab();
    }
}
