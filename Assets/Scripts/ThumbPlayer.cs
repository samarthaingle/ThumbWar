using UnityEngine;
using System;

public class ThumbPlayer : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Input")]
    public KeyCode left;
    public KeyCode right;
    public KeyCode thumbDown;

    [Header("Safe Zone")]
    public float minX;
    public float maxX;

    [Header("Sprites")]
    public Sprite thumbUpSprite;
    public Sprite thumbDownSprite;

    [Header("Debug")]
    public string playerId = "P1";

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    ThumbState state;

    Vector3 startPosition;
    bool movementEnabled = true;

    public float lastThumbDownTime { get; private set; }

    // Event fired when thumb goes down
    public Action<ThumbPlayer> onThumbDown;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        state = ThumbState.Idle;
        startPosition = transform.position;

        // Safety: if thumbUpSprite not assigned, use current sprite
        if (thumbUpSprite == null && spriteRenderer != null)
            thumbUpSprite = spriteRenderer.sprite;
    }

    void Update()
    {
        HandleMovement();
        HandleThumbDown();
    }

    void LateUpdate()
    {
        ClampToSafeZone();
    }

    // =========================
    // BASIC MOVEMENT
    // =========================
    void HandleMovement()
    {
        if (!movementEnabled)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float dir = 0f;
        if (Input.GetKey(left))
            dir = -1f;
        else if (Input.GetKey(right))
            dir = 1f;

        rb.linearVelocity = new Vector2(dir * moveSpeed, 0f);
    }

    // =========================
    // THUMB DOWN LOGIC + SPRITE
    // =========================
    void HandleThumbDown()
    {
        if (Input.GetKeyDown(thumbDown))
        {
            state = ThumbState.ThumbDown;
            lastThumbDownTime = Time.time;

            SetThumbSprite(true);

            Debug.Log($"[THUMB DOWN] {playerId} @ {lastThumbDownTime:F3}");
            onThumbDown?.Invoke(this);
        }

        if (Input.GetKeyUp(thumbDown))
        {
            state = ThumbState.Idle;
            SetThumbSprite(false);

            Debug.Log($"[THUMB UP] {playerId}");
        }
    }

    void SetThumbSprite(bool isDown)
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.sprite = isDown ? thumbDownSprite : thumbUpSprite;
    }

    public bool IsThumbDown()
    {
        return state == ThumbState.ThumbDown;
    }

    // =========================
    // CONTROL HELPERS
    // =========================
    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        if (!enabled)
            rb.linearVelocity = Vector2.zero;
    }

    public void ResetToStartPosition()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector2.zero;

        // Reset visual state
        state = ThumbState.Idle;
        SetThumbSprite(false);
    }

    // =========================
    // SAFE ZONE CLAMP
    // =========================
    void ClampToSafeZone()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    // =========================
    // DEBUG SAFE ZONE GIZMOS
    // =========================
    void OnDrawGizmos()
    {
        Gizmos.color = playerId == "P1" ? Color.cyan : Color.magenta;

        float top = 5f;
        float bottom = -5f;

        Gizmos.DrawLine(new Vector3(minX, bottom, 0), new Vector3(minX, top, 0));
        Gizmos.DrawLine(new Vector3(maxX, bottom, 0), new Vector3(maxX, top, 0));
    }
}
