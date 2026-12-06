using UnityEngine;

namespace OperationZero
{
    public class SafeZone : MonoBehaviour
    {
        [SerializeField] private Transform zoneVisual;
        [SerializeField] private float startRadius = 250f;
        [SerializeField] private float endRadius = 25f;
        [SerializeField] private float shrinkDuration = 600f;
        [SerializeField] private float damagePerSecond = 2f;

        public float CurrentRadius { get; private set; }

        private void Start()
        {
            CurrentRadius = startRadius;
            UpdateVisual();
        }

        private void Update()
        {
            float t = Mathf.Clamp01(Time.timeSinceLevelLoad / Mathf.Max(1f, shrinkDuration));
            CurrentRadius = Mathf.Lerp(startRadius, endRadius, t);
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (zoneVisual != null)
                zoneVisual.localScale = new Vector3(CurrentRadius * 2f, zoneVisual.localScale.y, CurrentRadius * 2f);
        }

        public bool IsOutside(Vector3 position)
        {
            Vector2 a = new Vector2(position.x, position.z);
            Vector2 b = new Vector2(transform.position.x, transform.position.z);
            return Vector2.Distance(a, b) > CurrentRadius;
        }

        public float DamagePerSecond => damagePerSecond;
    }
}
