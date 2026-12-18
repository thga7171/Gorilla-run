using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Simple tracked-hand push-off locomotion for a room-scale VR player.
/// Attach to the PlayerRoot. The editor bootstrap creates the camera and hands.
/// </summary>
[DefaultExecutionOrder(100)]
public class GorrilaRunPlayer : MonoBehaviour
{
    [Header("Rig")]
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;

    [Header("Movement")]
    [Range(0.05f, 0.5f)] public float handRadius = 0.14f;
    public float pushMultiplier = 1.15f;
    public float maxSpeed = 7.5f;
    public float gravity = 9.81f;
    public float maxFallSpeed = 12f;
    public float jumpBoost = 2.2f;
    public LayerMask worldMask = ~0;

    private Vector3 lastLeft;
    private Vector3 lastRight;
    private Vector3 velocity;
    private bool ready;

    void Start()
    {
        if (leftHand != null) lastLeft = leftHand.position;
        if (rightHand != null) lastRight = rightHand.position;
        ready = true;
    }

    void FixedUpdate()
    {
        if (!ready || leftHand == null || rightHand == null) return;

        Vector3 leftNow = leftHand.position;
        Vector3 rightNow = rightHand.position;
        Vector3 leftDelta = leftNow - lastLeft;
        Vector3 rightDelta = rightNow - lastRight;

        bool leftTouch = Physics.CheckSphere(leftNow, handRadius, worldMask, QueryTriggerInteraction.Ignore);
        bool rightTouch = Physics.CheckSphere(rightNow, handRadius, worldMask, QueryTriggerInteraction.Ignore);

        Vector3 push = Vector3.zero;
        if (leftTouch && leftDelta.sqrMagnitude > 0.000001f) push -= leftDelta;
        if (rightTouch && rightDelta.sqrMagnitude > 0.000001f) push -= rightDelta;

        if (push.sqrMagnitude > 0f)
        {
            Vector3 horizontal = Vector3.ProjectOnPlane(push, Vector3.up);
            velocity += horizontal * (pushMultiplier / Mathf.Max(Time.fixedDeltaTime, 0.001f));
            if (push.y > 0.02f) velocity.y = Mathf.Max(velocity.y, push.y * jumpBoost / Time.fixedDeltaTime);
        }

        velocity.y -= gravity * Time.fixedDeltaTime;
        velocity.y = Mathf.Max(velocity.y, -maxFallSpeed);
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        Vector3 move = velocity * Time.fixedDeltaTime;
        if (move.sqrMagnitude > 0f)
        {
            Vector3 before = transform.position;
            transform.position += move;
            if (Physics.CheckCapsule(transform.position + Vector3.up * 0.25f,
                                     transform.position + Vector3.up * 1.45f,
                                     0.22f, worldMask, QueryTriggerInteraction.Ignore))
            {
                transform.position = before;
                velocity *= 0.25f;
            }
        }

        if (Physics.Raycast(transform.position + Vector3.up * 0.15f, Vector3.down, 0.3f, worldMask))
            velocity.y = Mathf.Max(velocity.y, 0f);

        lastLeft = leftHand.position;
        lastRight = rightHand.position;
    }
}
