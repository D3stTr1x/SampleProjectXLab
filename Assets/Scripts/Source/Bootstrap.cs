using SO;
using States;
using Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private InputActionAsset m_inputActionAsset;
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerMovementView m_playerMovement;
        [SerializeField] private PlayerConfig m_playerConfig;

        private StateMachine m_stateMachine;

        private void Awake()
        {
           m_stateMachine = new StateMachine();
           InputActionMap actionMap = m_inputActionAsset.FindActionMap("Player");

           m_stateMachine.Register(new GamePlayState(m_playerSpawnPoint, m_playerMovement, actionMap, m_playerConfig));

           m_stateMachine.ChangeState<GamePlayState>();
        }

        private void Update()
        {
            m_stateMachine.Update();
        }
    }
}
