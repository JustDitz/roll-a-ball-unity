using UnityEngine;

[RequireComponent(typeof(MeshCollider))]
public sealed class CornerBumper : MonoBehaviour
{
    [SerializeField] private float kickSpeed = 8f;

    private void OnCollisionEnter(Collision hit)
    {
        var ball = hit.rigidbody;
        if (ball == null || !ball.TryGetComponent<PlayerController>(out var player) || !player.RoundActive) return;

        // The origin of the corner is the center of its quarter-circle.
        var inward = transform.position - ball.worldCenterOfMass;
        inward.y = 0f;
        inward.Normalize();
        var velocity = ball.linearVelocity;
        var side = Vector3.ProjectOnPlane(new Vector3(velocity.x, 0f, velocity.z), inward);
        ball.linearVelocity = inward * kickSpeed + Vector3.ClampMagnitude(side, 4f) + Vector3.up * velocity.y;
    }
}
