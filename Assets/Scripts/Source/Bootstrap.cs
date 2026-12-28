using TopDownSample.Pause;
using TopDownSample.States;
using TopDownSample.Input;
using TopDownSample.Source;
using UnityEngine;
using UnityEngine.InputSystem;
using TopDownSample.Weapons;

namespace TopDownSample.Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private Carpet m_carpet;
        [SerializeField] private InputActionAsset m_inputActionAsset;

        private StateMachine m_stateMachine;

        private void Awake()
        {
            m_stateMachine = new StateMachine();

            InputActionMap playerActionMap =
                m_inputActionAsset.FindActionMap(InputActionNames.PlayerActionMap);

            InputActionMap uiActionMap =
                m_inputActionAsset.FindActionMap(InputActionNames.UIActionMap);

            m_stateMachine.Register(new GamePlayState(
                m_carpet.PlayerSpawnPoint,
                playerActionMap,
                m_carpet.PlayerConfig,
                m_carpet.FollowCamera,
                m_carpet.PlayerDashView,
                m_stateMachine,
                m_carpet.PlayerView,
                m_carpet.Camera,
                m_carpet.WeaponConfig,
                m_carpet.ProjectileView));

            m_stateMachine.Register(new PauseState(
                m_carpet.PauseView,
                uiActionMap,
                m_stateMachine));

            m_stateMachine.ChangeState<GamePlayState>();
        }

        private void Update()
        {
            m_stateMachine.Update();
        }
    }
}
