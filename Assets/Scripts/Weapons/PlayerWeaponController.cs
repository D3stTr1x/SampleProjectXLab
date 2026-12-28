using System.Collections.Generic;
using TopDownSample.Projectile;
using TopDownSample.Source.Interface;
using TopDownSample.States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownSample.Weapons
{
    public class PlayerWeaponController : IController, ITickable
    {
        private readonly InputAction m_fireAction;
        private readonly PlayerWeaponModel m_playerWeaponModel;
        private readonly ProjectileView m_projectileView;
        private readonly Transform m_muzzle;

        private readonly List<ProjectileView> m_projectiles =
            new List<ProjectileView>();

        public PlayerWeaponController(
            InputAction fireAction,
            PlayerWeaponModel playerWeaponModel,
            ProjectileView projectileView,
            Transform muzzle)
        {
            m_fireAction = fireAction;
            m_playerWeaponModel = playerWeaponModel;
            m_projectileView = projectileView;
            m_muzzle = muzzle;
        }

        public void Enter()
        {
        }

        public void Exit()
        {
            ClearProjectiles();
        }

        public void Tick()
        {
            if (m_fireAction.IsPressed())
            {
                TryShoot();
            }

            m_playerWeaponModel.Update();

            for (int i = m_projectiles.Count - 1; i >= 0; i--)
            {
                ProjectileView projectileView = m_projectiles[i];

                float delta =
                    projectileView.ProjectileSpeed * Time.deltaTime;

                projectileView.Move(delta);

                if (projectileView.IsFinished)
                {
                    Object.Destroy(projectileView.gameObject);
                    m_projectiles.RemoveAt(i);
                }
            }
        }

        private void CreateAndInitProjectile()
        {
            var projectile = Object.Instantiate(
                m_projectileView,
                m_muzzle.position,
                m_muzzle.rotation);

            m_playerWeaponModel.InitProjectile(projectile);
            m_projectiles.Add(projectile);
        }

        private bool TryShoot()
        {
            if (!m_playerWeaponModel.CanShoot)
            {
                return false;
            }

            m_playerWeaponModel.Shoot();
            CreateAndInitProjectile();

            return true;
        }

        private void ClearProjectiles()
        {
            foreach (var projectile in m_projectiles)
            {
                if (projectile != null)
                {
                    Object.Destroy(projectile.gameObject);
                }
            }

            m_projectiles.Clear();
        }
    }
}
    
