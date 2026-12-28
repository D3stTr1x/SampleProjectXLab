using UnityEngine;
using UnityEngine.InputSystem;
using TopDownSample.States.Interfaces;
using TopDownSample.Movement;
using TopDownSample.PlayerCamera;
using TopDownSample.Dash;
using TopDownSample.Pause;
using TopDownSample.Aim;
using TopDownSample.Input;
using TopDownSample.Source;
using TopDownSample.Player;
using TopDownSample.SO;
using TopDownSample.Projectile;
using TopDownSample.Weapons;

namespace TopDownSample.States
{
    public class GamePlayState : IGameState, IActivate, IUpdatable
    {
       
        private readonly InputActionMap m_actionMap;
        private readonly FollowCamera m_followCamera;
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly StateMachine m_stateMachine;
        private PlayerView m_playerView;
        private readonly ControllersGroup m_controllersGroup;


        public GamePlayState(
            Transform spawnPoint,
            InputActionMap actionMap,
            PlayerConfig playerConfig,
            FollowCamera followCamera,
            DashView playerDashView,
            StateMachine stateMachine,
            PlayerView playerView,
            UnityEngine.Camera camera,
            WeaponConfig weaponConfig,
            ProjectileView projectileView)
        {
            m_actionMap = actionMap;
            m_stateMachine = stateMachine;
            m_controllersGroup = new ControllersGroup();

            m_playerView = UnityEngine.Object.Instantiate(playerView, spawnPoint);
            followCamera.SetTarget(m_playerView.transform);

            DashModel dashModel = new DashModel(playerConfig);

            InputAction dashInput = actionMap.FindAction(InputActionNames.Dash);
            InputAction goPause = actionMap.FindAction(InputActionNames.Pause);
            InputAction aim = actionMap.FindAction(InputActionNames.Aim);
            InputAction fire = actionMap.FindAction(InputActionNames.Fire);

            m_playerMovementModel = new PlayerMovementModel(playerConfig);
            var playerAimModel = new PlayerAimModel();
            var playerWeaponModel = new PlayerWeaponModel(weaponConfig);
            PlayerMovementView playerMovementView = m_playerView.playerMovementView;

            PlayerMovementView playerViewPlayerMovementView =
                m_playerView.playerMovementView;

            m_controllersGroup.Add(new DashController(
                dashModel, playerDashView, dashInput, playerViewPlayerMovementView));

            m_controllersGroup.Add(new PlayerSampleController(
                spawnPoint, m_playerView));

            m_controllersGroup.Add(new PlayerMovementController(
                m_playerMovementModel, playerViewPlayerMovementView, m_actionMap));

            m_controllersGroup.Add(new RequestPauseController(goPause, GoPause));
            m_controllersGroup.Add(new PlayerAimController(
                camera,
                aim,
                playerMovementView,
                playerAimModel));
            m_controllersGroup.Add(new PlayerWeaponController(
                fire,
                playerWeaponModel,
                projectileView,
                m_playerView.Muzzle));
           
        }

        public void Enter()
        {
            m_controllersGroup.Enter();
        }

        public void Exit()
        {
            m_controllersGroup.Exit();

            //Object.Destroy(m_playerView);
            //m_playerView = null;
        }
        
        public void Activate()
        {
            m_actionMap.Enable();
            Application.focusChanged += ApplicationOnfocusChanged;
        }

        public void Deactivate()
        {
            m_actionMap.Disable();
            Application.focusChanged -= ApplicationOnfocusChanged;
        }

        public void Update()
        {
            m_controllersGroup.Tick();
        }
        public void ApplicationOnfocusChanged(bool isFocused)
        {
            if (!isFocused)
            {
                GoPause();
            }
        }
        
        private void GoPause()
        {
            m_stateMachine.PushState<PauseState>();
        }
    }
}
