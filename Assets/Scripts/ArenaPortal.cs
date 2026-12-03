using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(SphereCollider))]
public sealed class ArenaPortal : MonoBehaviour
{
    [SerializeField] private ArenaPortal destination;
    [SerializeField] private Transform exit;
    private readonly Dictionary<Rigidbody, float> blockedUntil = new();

    private void OnTriggerEnter(Collider other)
    {
        var body = other.attachedRigidbody;
        if (body == null || destination == null || destination.exit == null) return;
        if (blockedUntil.TryGetValue(body, out var until) && Time.time < until) return;

        var arrival = destination.exit;
        if (body.TryGetComponent<NavMeshAgent>(out var agent))
        {
            if (!agent.isOnNavMesh) return;
            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            if (!NavMesh.SamplePosition(arrival.position, out var hit, 1f, filter) || !agent.Warp(hit.position)) return;
            agent.ResetPath();
        }
        else if (body.TryGetComponent<PlayerController>(out var player) && player.RoundActive)
        {
            var planarVelocity = Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up);
            body.position = arrival.position + Vector3.up * .54f;
            body.linearVelocity = arrival.forward * Mathf.Min(planarVelocity.magnitude, 7f);
        }
        else return;

        // Both directions share a short lockout for this specific traveller.
        blockedUntil[body] = destination.blockedUntil[body] = Time.time + .5f;
    }
}
