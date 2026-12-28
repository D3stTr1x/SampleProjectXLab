using TopDownSample.States.Interfaces;
using TopDownSample.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using TopDownSample.Movement;
using TopDownSample.Source.Interface;

namespace TopDownSample.Movement
{
    public class PlayerMovementController : IController, ITickable
    {
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly InputAction m_moveAction;
        private readonly PlayerMovementView m_playerMovementView;

        public PlayerMovementController(
            PlayerMovementModel playerMovementModel,
            PlayerMovementView playerMovementView,
            InputActionMap inputActionMap)
        {
            m_playerMovementModel = playerMovementModel;
            m_playerMovementView = playerMovementView;

            m_moveAction = inputActionMap.FindAction(InputActionNames.Move);
        }

        public void Enter()
        {
           
        }

        public void Tick()
        {
            Vector2 move = m_moveAction.ReadValue<Vector2>();

            if(move == Vector2.zero)
            {
                return;
            }

            Debug.Log(move);
            Vector3 movement = m_playerMovementModel.GetOffset(new Vector3(move.x, 0, move.y));
            m_playerMovementView.Move(movement);
        }

        public void Exit()
        {

        }
    }
}