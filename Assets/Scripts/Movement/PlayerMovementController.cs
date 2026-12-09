using States.Interfaces;

namespace Movement
{
    public class PlayerMovementController : IController
    {
        private readonly PlayerMovementView m_playerMovementView;
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly InputActiion m_inputAction;

        public PlayerMovementController(
            InputActiionMap 
            PlayerMovementView playerMovementView,
            PlayerMovementModel playerMovementModel)
        {
            m_playerMovementView = playerMovementView;
            m_playerMovementModel = playerMovementModel;
        }

        public void Enter()
        {

        }

        public void Update()
        {
           m_inputAction =
           var test = m_inputAction.ReadValue<
        }

        public void Exit()
        {

        }
    }
}