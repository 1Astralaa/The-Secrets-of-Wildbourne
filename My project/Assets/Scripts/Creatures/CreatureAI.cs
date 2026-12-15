using UnityEngine;
using UnityEngine.AI;

public class CreatureAI : MonoBehaviour
{
    public NavMeshAgent agent;

    public Transform player;

    public LayerMask whatIsGround, whatIsPlayer;

    // Reaction variables (what the Enemy does when it sees the player).
    public enum Reaction { StopAndStare, RunAway }
    public Reaction reaction = Reaction.StopAndStare;

    // Fleeing variables.
    public float fleeDistance = 15f;

    // Patrolling variables.
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;

    // State variables.
    public float sightRange;
    public bool playerInSightRange;

    private void Awake()
    {
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        // This checks for the sight range.
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);

        if (!playerInSightRange) Patrolling();
        if (playerInSightRange) ReactToPlayer();
    }

    private void Patrolling()
    {
        // This checks for a set walk point (how far they walk).
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
            agent.SetDestination(walkPoint);

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        // This checks if the walk point is reached.
        if (distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;
    }

    private void SearchWalkPoint()
    {
        // This calculates random points within the range.
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
            walkPointSet = true;
    }

    private void ReactToPlayer()
    {
        // This resets the walk point so the Enemy picks a new one after.
        walkPointSet = false;

        // This checks which reaction the Enemy uses.

        if (reaction == Reaction.StopAndStare) StopAndStare();
        if (reaction == Reaction.RunAway) RunAway();
    }

    private void StopAndStare()
    {
        // Forces Enemy to stay still.
        agent.SetDestination(transform.position);

        // This makes the Enemy look at the player (without tilting).
        Vector3 lookTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(lookTarget);
    }

    private void RunAway()
    {
        // This calculates a point away from the player.
        Vector3 awayFromPlayer = (transform.position - player.position).normalized;
        Vector3 fleePoint = transform.position + awayFromPlayer * fleeDistance;

        // This checks if the flee point is on the NavMesh.
        if (NavMesh.SamplePosition(fleePoint, out NavMeshHit hit, fleeDistance, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    private void OnDrawGizmosSelected()
    {
        // This draws the Enemy sight range.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}
