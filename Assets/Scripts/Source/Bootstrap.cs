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

        private StateMachine m_stateMachine;

        private void Awake()
        {
           m_stateMachine = new StateMachine();
           InputActionAsset actionMap = m_inputActionAsset.FindActionMap("Player");
           InputAction moveInputAction = actionMap.FindAction("Move");
           var input = moveInputAction.ReadValue<Vector2>();
           Vector3 direction = new Vector3(input.x, 0, input.y);

           m_stateMachine.Register(new GamePlayState(m_playerSpawnPoint, m_playerMovement));

           m_stateMachine.ChangeState<GamePlayState>();
        }
    }
}
