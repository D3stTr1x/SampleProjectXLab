using System;
using JetBrains.Annotations;
using TopDownSample.States.Interfaces;
using UnityEngine.InputSystem;

namespace TopDownSample.Pause
{
    public class RequestPauseController : IController
    {
        private readonly InputAction m_pauseInput;
        private readonly Action m_requestPause;

        public RequestPauseController(InputAction pauseInput, Action requestPause)
        {
            m_pauseInput = pauseInput;
            m_requestPause = requestPause;
        }

        public void Enter()
        {
            m_pauseInput.Enable();
            m_pauseInput.performed += PauseInputOnPerformed;
        }

        public void Exit()
        {
            m_pauseInput.Disable();
            m_pauseInput.performed -= PauseInputOnPerformed;
        }

        private void PauseInputOnPerformed(InputAction.CallbackContext obj)
        {
            m_requestPause?.Invoke();
        }


    }
}