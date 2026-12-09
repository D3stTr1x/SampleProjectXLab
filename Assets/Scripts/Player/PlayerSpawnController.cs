using States.Interfaces;
using UnityEngine;

namespace Movement
{
    public class PlayerSpawnController : IController
    {
        private Transform m_spawnPoint;
        private PlayerMovementView m_playerMovement;

        private PlayerMovementView currentPlayerMovement;

        public PlayerSpawnController(Transform spawnPoint, PlayerMovementView playerMovement)
        {
            m_spawnPoint = spawnPoint;
            m_playerMovement = playerMovement;
        }

        public void Enter()
        {
            currentPlayerMovement = Object.Instantiate(m_playerMovement, m_spawnPoint.position, m_spawnPoint.rotation);
        }

        public void Exit()
        {
            Object.Destroy(currentPlayerMovement);
        }
    }
}