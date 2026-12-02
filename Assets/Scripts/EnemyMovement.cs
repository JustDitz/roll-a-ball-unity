using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    private NavMeshAgent agent;
    private float nextPathUpdate;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        // Start runs after the scene's NavMeshSurface has registered its baked data.
        var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
        if (NavMesh.SamplePosition(transform.position, out var spawn, 1f, filter))
        {
            transform.position = spawn.position;
            agent.enabled = true;
        }
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh || Time.time < nextPathUpdate) return;
        nextPathUpdate = Time.time + .15f;
        // Pickups are on the floor, but the player can also roll up onto the ramp.
        Vector3 groundPosition = player.position - Vector3.up * .5f;
        if (NavMesh.SamplePosition(groundPosition, out var closest, 2f, agent.areaMask))
            agent.SetDestination(closest.position);
    }
}
