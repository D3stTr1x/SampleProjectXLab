using UnityEngine;
using States.Interfaces;
using Movement;

namespace States
{
    public class GamePlayState : IGameState
    {
        private readonly PlayerSpawnController m_playerSpawnController;
        private readonly PlayerMovementController m_playerMovementController;
        private readonly Transform m_spawnPoint;

        public GamePlayState(Transform spawnPoint, PlayerMovementView playerMovement)
        {
            m_spawnPoint = spawnPoint;
            var playerMovementModel = new PlayerMovementModel();
            m_playerSpawnController = new PlayerSpawnController(spawnPoint, playerMovement);
            m_playerMovementController = new PlayerMovementController(playerMovement, playerMovementModel);
        }

        public void Enter()
        {
            m_playerSpawnController.Enter();
        }

        public void Exit()
        {
            m_playerSpawnController.Exit();
        }

    }
}
