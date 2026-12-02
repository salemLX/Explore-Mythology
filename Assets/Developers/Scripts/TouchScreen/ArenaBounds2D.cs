using UnityEngine;

// Author: Salem
// Created: 28-11-2026
// Description: Automatically adjusts the 2D arena


// boundaries to the camera's visible area.
[RequireComponent(typeof(Camera))]
public class ArenaBounds2D : MonoBehaviour
{
    [Header("Ground")]
    [SerializeField] private BoxCollider2D ground;

    [Header("Optional Walls")]
    [SerializeField] private BoxCollider2D leftWall;
    [SerializeField] private BoxCollider2D rightWall;
    [SerializeField] private bool useWalls = false;

    [Header("Invisible Barriers")]
    [SerializeField] private BoxCollider2D leftBarrier;
    [SerializeField] private BoxCollider2D rightBarrier;
    [SerializeField] private BoxCollider2D topBarrier;

    [Header("Settings")]
    [SerializeField] private float thickness = 1f;
    [SerializeField] private float barrierThickness = 1f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (cam == null || !cam.orthographic)
            return;

        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;

        Vector3 center = cam.transform.position;

        // Ground
        Resize(
            ground,
            new Vector2(
                center.x,
                center.y - height / 2f + thickness / 2f
            ),
            new Vector2(width, thickness)
        );

        // Invisible barriers outside camera view
        Resize(
            leftBarrier,
            new Vector2(
                center.x - width / 2f - barrierThickness / 2f,
                center.y
            ),
            new Vector2(barrierThickness, height + 2f)
        );

        Resize(
            rightBarrier,
            new Vector2(
                center.x + width / 2f + barrierThickness / 2f,
                center.y
            ),
            new Vector2(barrierThickness, height + 2f)
        );

        // Top invisible barrier
        Resize(
            topBarrier,
            new Vector2(
                center.x,
                center.y + height / 2f + barrierThickness / 2f
            ),
            new Vector2(
                width + barrierThickness * 2f,
                barrierThickness
            )
        );

        // Optional visible walls
        UpdateWall(
            leftWall,
            new Vector2(
                center.x - width / 2f + thickness / 2f,
                center.y
            ),
            new Vector2(thickness, height)
        );

        UpdateWall(
            rightWall,
            new Vector2(
                center.x + width / 2f - thickness / 2f,
                center.y
            ),
            new Vector2(thickness, height)
        );
    }

    private void UpdateWall(
        BoxCollider2D wall,
        Vector2 position,
        Vector2 size)
    {
        if (wall == null)
            return;

        wall.enabled = useWalls;

        SpriteRenderer sprite =
            wall.GetComponent<SpriteRenderer>();

        if (sprite != null)
            sprite.enabled = useWalls;

        if (useWalls)
            Resize(wall, position, size);
    }

    private void Resize(
        BoxCollider2D col,
        Vector2 position,
        Vector2 size)
    {
        if (col == null)
            return;

        col.transform.position = new Vector3(
            position.x,
            position.y,
            col.transform.position.z
        );

        col.size = size;

        // Resize visible sprites when present.
        SpriteRenderer sprite =
            col.GetComponent<SpriteRenderer>();

        if (sprite != null)
        {
            sprite.drawMode = SpriteDrawMode.Tiled;
            sprite.size = size;
        }
    }
}
