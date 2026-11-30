using UnityEngine;
using UnityEngine;

// Author: Salem
// Created: 30-11-2026
// Description: Controls the cow's panic expression.

public class CowPanicExpression : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SkinnedMeshRenderer cowRenderer;

    [Header("Expression")]
    [SerializeField] private string blendShapeName = "Shock";
    [SerializeField] private float transitionSpeed = 300f;

    private NPCBase npc;
    private int blendShapeIndex = -1;

    private void Awake()
    {
        npc = GetComponentInParent<NPCBase>();

        if (cowRenderer == null)
            cowRenderer = GetComponent<SkinnedMeshRenderer>();

        if (cowRenderer == null || cowRenderer.sharedMesh == null)
            return;

        blendShapeIndex = cowRenderer.sharedMesh
            .GetBlendShapeIndex(blendShapeName);

        if (blendShapeIndex < 0)
        {
            Debug.LogWarning(
                $"BlendShape {blendShapeName} not found!",
                this
            );
            return;
        }

        cowRenderer.SetBlendShapeWeight(blendShapeIndex, 0f);
    }

    private void LateUpdate()
    {
        if (npc == null || cowRenderer == null ||
            blendShapeIndex < 0)
            return;

        float targetWeight =
            npc.enabled && npc.IsPanicking ? 100f : 0f;

        float currentWeight =
            cowRenderer.GetBlendShapeWeight(blendShapeIndex);

        float newWeight = Mathf.MoveTowards(
            currentWeight,
            targetWeight,
            transitionSpeed * Time.deltaTime
        );

        cowRenderer.SetBlendShapeWeight(
            blendShapeIndex,
            newWeight
        );
    }
}
