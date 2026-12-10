using UnityEngine;
using UnityEngine.InputSystem;
using States.Interfaces;
using Movement;
using SO;

namespace States
{
    public class GamePlayState : IGameState, IActivate, IUpdatable
    {
        private readonly PlayerSpawnController m_playerSpawnController;
        private readonly PlayerMovementController m_playerMovementController;
        private readonly InputActionMap m_actionMap;

        public GamePlayState(
            Transform spawnPoint,
            PlayerMovementView playerMovement,
            InputActionMap actionMap, 
            PlayerConfig playerConfig)
        {
            m_actionMap = actionMap;
            var playerMovementModel = new PlayerMovementModel(playerConfig);
            m_playerSpawnController = new PlayerSpawnController(spawnPoint, playerMovement, playerMovementModel);
            m_playerMovementController = new PlayerMovementController(playerMovementModel, m_actionMap);
        }

        public void Enter()
        {
            m_playerSpawnController.Enter();
            m_playerMovementController.Enter();
        }

        public void Exit()
        {
            m_playerSpawnController.Exit();
            m_playerMovementController.Exit();
        }
        
        public void Activate()
        {
            m_actionMap.Enable();
        }

        public void Deactivate()
        {
            m_actionMap.Disable();
        }

        public void Update()
        {
            m_playerMovementController.Update();
        }
    }
}
