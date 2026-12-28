using UnityEngine;

namespace TopDownSample.SO
{
    [CreateAssetMenu(fileName = "WeaponConfig", menuName = "SO/WeaponConfigs")]
    public class WeaponConfig : ScriptableObject
    {
        public float AttackDistance => m_attackDistance;
        public float Cooldown => m_cooldown;
        public float Damage => m_damage;
        public float Speed => m_speed;

        [SerializeField] [Range(1f, 100f)]
        private float m_attackDistance;

        [SerializeField] [Range(0.01f, 1.5f)]
        private float m_cooldown;

        [SerializeField] [Range(1f, 100f)]
        private float m_damage;

        [SerializeField] [Range(1f, 100f)]
        private float m_speed;

        // Spread, Capacity, Reload Time, Damage
    }
}
