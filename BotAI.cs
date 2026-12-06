using UnityEngine;
using UnityEngine.AI;

namespace OperationZero
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class BotAI : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float repathInterval = 0.35f;
        [SerializeField] private float detectionRange = 35f;
        private NavMeshAgent agent;
        private float nextRepath;

        private void Awake() => agent = GetComponent<NavMeshAgent>();

        public void SetTarget(Transform newTarget) => target = newTarget;

        private void Update()
        {
            if (target == null || agent == null || !agent.isOnNavMesh) return;
            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > detectionRange)
            {
                agent.ResetPath();
                return;
            }

            if (Time.time >= nextRepath)
            {
                nextRepath = Time.time + repathInterval;
                agent.SetDestination(target.position);
            }
        }
    }
}
