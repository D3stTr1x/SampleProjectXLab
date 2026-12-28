using UnityEngine;

namespace TopDownSample.Projectile
{
    public class ProjectileView : MonoBehaviour
    {
        public float ProjectileSpeed => m_speed;
        public bool IsFinished => m_distanceLeft <= 0f;

        private float m_distanceLeft;
        private float m_speed;
        private float m_damage;

        public void Init(float distance, float speed, float damage)
        {
            m_distanceLeft = distance;
            m_speed = speed;
            m_damage = damage;
        }

        public void Move(float delta)
        {
            delta = Mathf.Min(delta, m_distanceLeft);

            transform.position += transform.forward * delta;
            m_distanceLeft -= delta;
        }
    }
}