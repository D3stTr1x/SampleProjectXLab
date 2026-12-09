using States.Interfaces;

namespace Movement
{
    public class PlayerMovementController : IController
    {
        private readonly PlayerMovementView m_playerMovementView;
        private readonly PlayerMovementModel m_playerMovementModel;

        public PlayerMovementController(
            PlayerMovementView playerMovementView,
            PlayerMovementModel playerMovementModel)
        {
            m_playerMovementView = playerMovementView;
            m_playerMovementModel = playerMovementModel;
        }

        public void Enter()
        {

        }

        public void Exit()
        {

        }
    }
}