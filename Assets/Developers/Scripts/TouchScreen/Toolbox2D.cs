using System.Collections;
using UnityEngine;

// Author: Salem
// Created: 29-11-2026
// Description: Animated toolbox with item spawning.

public class Toolbox2D : MonoBehaviour
{
    [Header("Toolbox")]
    [SerializeField] private SpriteRenderer bagRenderer;
    [SerializeField] private GameObject itemsPanel;
    [SerializeField] private SpriteRenderer backgroundBar;

    [Header("Items")]
    [SerializeField] private ToolboxItemButton2D[] itemButtons;

    [Header("Animation")]
    [SerializeField] private float itemSpacing = 2f;
    [SerializeField] private float slideDuration = 0.3f;
    [SerializeField] private float delayBetweenItems = 0.1f;
    [SerializeField] private float backgroundPadding = 0.6f;

    [Header("Spawning")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Camera arenaCamera;

    [Header("Visuals")]
    [SerializeField, Range(0f, 1f)]
    private float darkenAmount = 0.4f;

    private Color originalColor;
    private float barRightX;
    private float barHeight;
    private float barY;
    private float barZ;

    private bool isOpen;
    private bool isAnimating;

    private void Awake()
    {
        if (bagRenderer == null)
            bagRenderer = GetComponent<SpriteRenderer>();

        if (bagRenderer != null)
            originalColor = bagRenderer.color;

        // Start every button behind the bag.
        foreach (ToolboxItemButton2D button in itemButtons)
        {
            if (button == null)
                continue;

            Transform item = button.transform;

            item.localPosition = new Vector3(
                0f,
                item.localPosition.y,
                item.localPosition.z
            );

            if (button.TryGetComponent(out Collider2D col))
                col.enabled = false;
        }

        if (backgroundBar != null)
        {
            backgroundBar.drawMode = SpriteDrawMode.Tiled;

            barHeight = backgroundBar.size.y;

            Vector3 pos = backgroundBar.transform.localPosition;

            barRightX = pos.x + backgroundBar.size.x / 2f;
            barY = pos.y;
            barZ = pos.z;

            SetBarWidth(0f);
        }

        if (itemsPanel != null)
            itemsPanel.SetActive(false);
    }

    public void ToggleToolbox()
    {
        if (isAnimating)
            return;

        StartCoroutine(AnimateToolbox(!isOpen));
    }

    private IEnumerator AnimateToolbox(bool opening)
    {
        isAnimating = true;
        isOpen = opening;
        UpdateBagColor();

        if (opening && itemsPanel != null)
            itemsPanel.SetActive(true);

        foreach (ToolboxItemButton2D button in itemButtons)
        {
            if (button != null &&
                button.TryGetComponent(out Collider2D col))
                col.enabled = false;
        }

        float duration = Mathf.Max(0.01f, slideDuration);
        float stagger = Mathf.Max(0f, delayBetweenItems);

        float totalDuration = duration +
            (itemButtons.Length - 1) * stagger;

        float timer = 0f;

        while (timer < totalDuration)
        {
            timer += Time.deltaTime;

            UpdateAnimationFrame(
                Mathf.Min(timer, totalDuration),
                opening,
                duration,
                stagger
            );

            yield return null;
        }

        UpdateAnimationFrame(
            totalDuration, opening, duration, stagger
        );

        if (!opening && itemsPanel != null)
            itemsPanel.SetActive(false);

        if (opening)
        {
            foreach (ToolboxItemButton2D button in itemButtons)
            {
                if (button != null &&
                    button.TryGetComponent(out Collider2D col))
                    col.enabled = true;
            }
        }

        isAnimating = false;
    }

    private void UpdateAnimationFrame(
        float time, bool opening,
        float duration, float stagger)
    {
        int count = itemButtons.Length;

        float[] progress = new float[count];
        float totalProgress = 0f;

        for (int i = 0; i < count; i++)
        {
            float startTime = opening
                ? i * stagger
                : (count - 1 - i) * stagger;

            float t = Mathf.Clamp01(
                (time - startTime) / duration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            progress[i] = opening ? t : 1f - t;
            totalProgress += progress[i];
        }

        // Move items while keeping their spacing.
        float activeSlots = 0f;

        for (int i = count - 1; i >= 0; i--)
        {
            activeSlots += progress[i];

            if (itemButtons[i] == null)
                continue;

            Transform item = itemButtons[i].transform;
            Vector3 position = item.localPosition;

            position.x = -activeSlots * itemSpacing;

            item.localPosition = position;
        }

        // Expand background continuously to the left.
        float width =
            totalProgress * itemSpacing +
            (count > 0 ? progress[0] * backgroundPadding : 0f);

        SetBarWidth(width);
    }


    private float GetCurrentBarWidth()
    {
        if (backgroundBar == null || !backgroundBar.enabled)
            return 0f;

        return backgroundBar.size.x;
    }

    private void SetBarWidth(float width)
    {
        if (backgroundBar == null)
            return;

        backgroundBar.enabled = width > 0.01f;

        float actualWidth = Mathf.Max(width, 0.01f);

        backgroundBar.size = new Vector2(
            actualWidth,
            barHeight
        );

        // Keep the RIGHT EDGE fixed.
        // Only the left edge expands.
        backgroundBar.transform.localPosition = new Vector3(
            barRightX - actualWidth / 2f,
            barY,
            barZ
        );
    }

    private void UpdateBagColor()
    {
        if (bagRenderer == null)
            return;

        Color dark = new Color(
            0f, 0f, 0f, originalColor.a
        );

        bagRenderer.color = isOpen
            ? Color.Lerp(originalColor, dark, darkenAmount)
            : originalColor;
    }

    public void SpawnItem(GameObject itemPrefab)
    {
        if (!isOpen || isAnimating ||
            itemPrefab == null || spawnPoint == null)
            return;

        GameObject spawned = Instantiate(
            itemPrefab,
            spawnPoint.position,
            itemPrefab.transform.rotation
        );

        // Give the spawned physics object the 2D camera.
        foreach (Grab grab in
                 spawned.GetComponentsInChildren<Grab>(true))
        {
            grab.SetArenaCamera(arenaCamera);
        }

        StartCoroutine(AnimateToolbox(false));
    }
}
