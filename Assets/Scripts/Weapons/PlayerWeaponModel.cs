using TopDownSample.SO;
using UnityEngine;
using TopDownSample.Projectile;
namespace TopDownSample.Weapons
{
    public class PlayerWeaponModel
    {
        public bool CanShoot => m_cooldownLeft <= 0f;

        private readonly WeaponConfig m_weaponConfig;

        private float m_cooldownLeft;

        public PlayerWeaponModel(WeaponConfig weaponConfig)
        {
            m_weaponConfig = weaponConfig;
        }

        public void Shoot()
        {
            m_cooldownLeft = m_weaponConfig.Cooldown;
        }
        public void InitProjectile(ProjectileView projectileView)
        {
            projectileView.Init(
                m_weaponConfig.AttackDistance,
                m_weaponConfig.Speed,
                m_weaponConfig.Damage);
        }
        public void Update()
        {
            if (m_cooldownLeft > 0f)
            {
                m_cooldownLeft -= Time.deltaTime;
            }
        }
    }
}