
using UnityEngine;
using UnityEngine.AI;

// Author: Salem
// Created: 30-11-2026
// Description: Makes NPC visuals hop while moving.

public class NPCMovementHop : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform visualRoot;

    [Header("Hop Settings")]
    [SerializeField] private float hopHeight = 0.15f;
    [SerializeField] private float hopFrequency = 2.5f;
    [SerializeField] private float transitionSpeed = 8f;
    [SerializeField] private float minMoveSpeed = 0.1f;

    private NavMeshAgent agent;
    private Vector3 originalPosition;

    private float phase;
    private float hopBlend;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (visualRoot == null || visualRoot == transform)
        {
            Debug.LogWarning(
                "Assign a visual child, not the NPC root!",
                this
            );

            enabled = false;
            return;
        }

        originalPosition = visualRoot.localPosition;
    }

    private void LateUpdate()
    {
        if (agent == null || visualRoot == null)
            return;

        bool isMoving =
            agent.isActiveAndEnabled &&
            agent.isOnNavMesh &&
            agent.velocity.sqrMagnitude >
            minMoveSpeed * minMoveSpeed;

        hopBlend = Mathf.MoveTowards(
            hopBlend,
            isMoving ? 1f : 0f,
            transitionSpeed * Time.deltaTime
        );

        if (isMoving)
        {
            phase += Time.deltaTime *
                hopFrequency * Mathf.PI * 2f;
        }

        float hop = (1f - Mathf.Cos(phase)) * 0.5f;

        Vector3 position = originalPosition;
        position.y += hop * hopHeight * hopBlend;

        visualRoot.localPosition = position;
    }

    private void OnDisable()
    {
        if (visualRoot != null)
            visualRoot.localPosition = originalPosition;
    }
}
