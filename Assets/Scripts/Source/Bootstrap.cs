using States;
using Movement;
using UnityEngine;

namespace Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerMovementView m_playerMovement;

        private StateMachine m_stateMachine;

        private void Awake()
        {
           m_stateMachine = new StateMachine();

           m_stateMachine.Register(new GamePlayState(m_playerSpawnPoint, m_playerMovement));

           m_stateMachine.ChangeState<GamePlayState>();
        }
    }
}
