using UnityEngine;
using UnityEngine.AI;

namespace CustomGame
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NPCPatrolAI : MonoBehaviour
    {
        public Transform[] waypoints;
        public float walkSpeed = 1.6f;
        NavMeshAgent agent;
        int next;
        float pauseUntil;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.speed = walkSpeed;
            agent.angularSpeed = 220;
            agent.stoppingDistance = .4f;
        }

        void Update()
        {
            if (waypoints == null || waypoints.Length == 0 || Time.time < pauseUntil) return;
            Transform target = waypoints[next % waypoints.Length];
            if (target == null) return;
            if (agent.isOnNavMesh)
            {
                if (!agent.hasPath) agent.SetDestination(target.position);
                if (!agent.pathPending && agent.remainingDistance < .6f) Next();
            }
            else
            {
                Vector3 delta = target.position - transform.position;
                delta.y = 0;
                if (delta.magnitude < .5f) { Next(); return; }
                transform.position += delta.normalized * walkSpeed * Time.deltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(delta.normalized), Time.deltaTime * 6f);
            }
        }

        void Next()
        {
            next = (next + 1) % waypoints.Length;
            pauseUntil = Time.time + Random.Range(.8f, 2.5f);
            if (agent.isOnNavMesh && waypoints[next] != null) agent.SetDestination(waypoints[next].position);
        }
    }
}
