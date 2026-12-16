using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 15f;
    public float catchDistance = 1.5f;
    public Transform[] patrolPoints;
    public AudioSource growl;

    NavMeshAgent agent;
    int patrolIndex;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToNextPoint();
    }

    void Update()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        if (dist < chaseRange)
        {
            agent.speed = 4f;
            agent.SetDestination(player.position);
            if (growl && !growl.isPlaying) growl.Play();
        }
        else
        {
            agent.speed = 2f;
            if (!agent.pathPending && agent.remainingDistance < 0.5f)
                GoToNextPoint();
        }

        if (dist < catchDistance)
            GameManager.Instance.GameOver();
    }

    void GoToNextPoint()
    {
        if (patrolPoints.Length == 0) return;
        agent.SetDestination(patrolPoints[patrolIndex].position);
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }
}
