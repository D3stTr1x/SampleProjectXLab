using TopDownSample.States.Interfaces;
using TopDownSample.Source.Interface;
using TopDownSample.Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownSample.Aim
{
    public class PlayerAimController : IController, ITickable
    {
        private readonly InputAction m_aimAction;
        private readonly PlayerMovementView m_movementView;
        private readonly PlayerAimModel m_playerAimModel;
        private readonly UnityEngine.Camera m_camera;

        public PlayerAimController(
            UnityEngine.Camera camera,
            InputAction aimAction,
            PlayerMovementView movementView,
            PlayerAimModel playerAimModel)
        {
            m_aimAction = aimAction;
            m_camera = camera;
            m_movementView = movementView;
            m_playerAimModel = playerAimModel;
        }

        public void Enter()
        {
            m_aimAction.performed += AimActionOnPerformed;
        }

        public void Exit()
        {
            m_aimAction.performed -= AimActionOnPerformed;
        }

        public void Tick()
        {
            Vector2 aim = m_aimAction.ReadValue<Vector2>();

            Vector3 cursorPoint = GetCursorPoint(aim);

            m_playerAimModel.SetOffset(cursorPoint);

            if (m_playerAimModel.Direction != Vector3.zero)
            {
                m_movementView.LookAt(m_playerAimModel.Direction);
            }
        }

        private void AimActionOnPerformed(InputAction.CallbackContext context)
        {
            Vector3 cursorPoint = GetCursorPoint(context.ReadValue<Vector2>());
            m_playerAimModel.SetOffset(cursorPoint);
        }

        private Vector3 GetCursorPoint(Vector3 position)
        {
            Ray ray = m_camera.ScreenPointToRay(position);

            Plane plane = new Plane(
                Vector3.up,
                m_movementView.position);

            if (plane.Raycast(ray, out float distance))
            {
                return ray.GetPoint(distance) - m_movementView.position;
            }

            return Vector3.zero;
        }
    }
}