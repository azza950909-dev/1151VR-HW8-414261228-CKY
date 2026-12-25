using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CloudPlatform : MonoBehaviour
{
    public enum MoveAxis { None, Horizontal, Vertical }

    [Header("移動設定")]
    [SerializeField] private MoveAxis moveAxis = MoveAxis.None;
    [SerializeField] private float moveDistance = 2f;
    [SerializeField] private float moveSpeed = 2f;

    [Header("限時停留設定")]
    [SerializeField] private bool timedCollapse = false;
    [SerializeField] private float standDuration = 1.5f;
    [SerializeField] private float respawnDelay = 3f;

    private Rigidbody2D rb;
    private Collider2D[] colliders;
    private SpriteRenderer[] renderers;
    private Vector2 startPos;
    private bool isCollapsing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        startPos = rb.position;
        colliders = GetComponentsInChildren<Collider2D>();
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        float offset = moveAxis == MoveAxis.None ? 0f : Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        Vector2 targetPos = startPos;

        if (moveAxis == MoveAxis.Horizontal) targetPos.x += offset;
        else if (moveAxis == MoveAxis.Vertical) targetPos.y += offset;

        rb.MovePosition(targetPos);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!timedCollapse || isCollapsing) return;
        if (!collision.collider.CompareTag("Player")) return;

        foreach (var contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f)
            {
                StartCoroutine(CollapseRoutine());
                break;
            }
        }
    }

    private IEnumerator CollapseRoutine()
    {
        isCollapsing = true;
        yield return new WaitForSeconds(standDuration);

        SetCloudActive(false);

        if (respawnDelay > 0f)
        {
            yield return new WaitForSeconds(respawnDelay);
            SetCloudActive(true);
        }

        isCollapsing = false;
    }

    private void SetCloudActive(bool active)
    {
        foreach (var r in renderers) r.enabled = active;
        foreach (var c in colliders) c.enabled = active;
    }
}
