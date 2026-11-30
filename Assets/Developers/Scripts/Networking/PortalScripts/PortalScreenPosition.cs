using UnityEngine;

// Author: Salem
// Created: 29-11-2026
// Description: Keeps the 2D portal positioned
// relative to the camera viewport.

public class PortalScreenPosition : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera arenaCamera;

    [Header("Screen Position")]
    [Range(0f, 1f)]
    [SerializeField] private float positionX = 0.4f;

    [Range(0f, 1f)]
    [SerializeField] private float positionY = 0.4f;

    private void LateUpdate()
    {
        if (arenaCamera == null)
            return;

        float distance =
            Vector3.Dot(
                transform.position - arenaCamera.transform.position,
                arenaCamera.transform.forward
            );

        if (distance <= 0f)
            return;

        Vector3 position = arenaCamera.ViewportToWorldPoint(
            new Vector3(positionX, positionY, distance)
        );

        transform.position = position;
    }
}
