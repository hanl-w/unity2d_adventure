using System;
using UnityEngine;

public class enemycontroller : MonoBehaviour
{
    public event Action onFixed;

    public float enemyspeed = 1.0f;
    public float moveRadius = 3.0f;
    public float minWaitTime = 0.5f;
    public float maxWaitTime = 2.0f;
    public float arriveDistance = 0.05f;
    public int maxTargetAttempts = 10;

    Rigidbody2D rigidbody2D;
    Collider2D bodyCollider;
    Animator animator;
    AudioSource audioSource;

    bool broken = true;
    public bool isBroken { get { return broken; } }

    Vector2 startPos;
    Vector2 targetPos;
    float waitTimer;
    bool isWaiting;

    readonly RaycastHit2D[] castResults = new RaycastHit2D[8];
    ContactFilter2D moveFilter;

    public ParticleSystem smokeparticleeffect;
    public ParticleSystem hiteffect;

    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        startPos = rigidbody2D.position;
        moveFilter.useTriggers = false;

        BeginWait();
    }

    void Update()
    {
        if (!broken)
        {
            return;
        }

        if (!isWaiting)
        {
            return;
        }

        waitTimer -= Time.deltaTime;
        animator.SetFloat("move x", 0);
        animator.SetFloat("move y", 0);

        if (waitTimer <= 0.0f)
        {
            PickNextTarget();
        }
    }

    void FixedUpdate()
    {
        if (!broken || isWaiting)
        {
            return;
        }

        Vector2 currentPos = rigidbody2D.position;
        Vector2 toTarget = targetPos - currentPos;

        if (toTarget.sqrMagnitude <= arriveDistance * arriveDistance)
        {
            BeginWait();
            return;
        }

        Vector2 direction = toTarget.normalized;
        float moveStep = enemyspeed * Time.fixedDeltaTime;
        Vector2 nextPos = Vector2.MoveTowards(currentPos, targetPos, moveStep);

        if (WillCollide(currentPos, nextPos))
        {
            PickNextTarget();
            return;
        }

        animator.SetFloat("move x", direction.x);
        animator.SetFloat("move y", direction.y);
        rigidbody2D.MovePosition(nextPos);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        player player = collision.gameObject.GetComponent<player>();
        if (player != null)
        {
            player.changehealth(-1);
        }
    }

    void BeginWait()
    {
        isWaiting = true;
        waitTimer = UnityEngine.Random.Range(minWaitTime, maxWaitTime);
    }

    void PickNextTarget()
    {
        isWaiting = false;

        for (int i = 0; i < maxTargetAttempts; i++)
        {
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * moveRadius;
            Vector2 candidate = startPos + randomOffset;

            if ((candidate - rigidbody2D.position).sqrMagnitude <= arriveDistance * arriveDistance)
            {
                continue;
            }

            if (PathIsClear(rigidbody2D.position, candidate))
            {
                targetPos = candidate;
                return;
            }
        }

        targetPos = rigidbody2D.position;
        BeginWait();
    }

    bool PathIsClear(Vector2 from, Vector2 to)
    {
        Vector2 delta = to - from;
        float distance = delta.magnitude;

        if (distance <= Mathf.Epsilon)
        {
            return true;
        }

        return !CastHitsObstacle(delta.normalized, distance);
    }

    bool WillCollide(Vector2 from, Vector2 to)
    {
        Vector2 delta = to - from;
        float distance = delta.magnitude;

        if (distance <= Mathf.Epsilon)
        {
            return false;
        }

        return CastHitsObstacle(delta.normalized, distance + 0.02f);
    }

    bool CastHitsObstacle(Vector2 direction, float distance)
    {
        if (bodyCollider == null)
        {
            return false;
        }

        int hitCount = bodyCollider.Cast(direction, moveFilter, castResults, distance);
        return hitCount > 0;
    }

    public void fix()
    {
        if (!broken)
        {
            return;
        }

        broken = false;
        isWaiting = false;
        rigidbody2D.simulated = false;

        if (smokeparticleeffect != null)
        {
            smokeparticleeffect.Stop();
        }

        if (animator != null)
        {
            animator.SetFloat("move x", 0);
            animator.SetFloat("move y", 0);
            animator.SetTrigger("fixed");
        }

        if (audioSource != null)
        {
            audioSource.Stop();
        }

        onFixed?.Invoke();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Application.isPlaying ? (Vector3)startPos : transform.position, moveRadius);
    }
}
