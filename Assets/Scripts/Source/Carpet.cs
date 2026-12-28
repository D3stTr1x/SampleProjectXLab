using TopDownSample.PlayerCamera;
using TopDownSample.Dash;
using TopDownSample.Pause;
using TopDownSample.Player;
using TopDownSample.SO;
using UnityEngine;
using UnityEngine.InputSystem;
using TopDownSample.SO;
using TopDownSample.Projectile;
namespace TopDownSample.Source
{
    public class Carpet : MonoBehaviour
    {
        public InputActionAsset InputActionAsset => m_inputActionAsset;
        public Transform PlayerSpawnPoint => m_playerSpawnPoint;
        public PlayerView PlayerView => m_playerView;
        public PlayerConfig PlayerConfig => m_playerConfig;
        public FollowCamera FollowCamera => m_followCamera;
        public PauseView PauseView => m_pauseView;
        public DashView PlayerDashView => m_playerDashView;
        public WeaponConfig WeaponConfig => m_weaponConfig;
        public ProjectileView ProjectileView => m_projectileView;
        public UnityEngine.Camera Camera => m_camera;

        [SerializeField] private InputActionAsset m_inputActionAsset;
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerView m_playerView;
        [SerializeField] private PlayerConfig m_playerConfig;
        [SerializeField] private FollowCamera m_followCamera;
        [SerializeField] private PauseView m_pauseView;
        [SerializeField] private DashView m_playerDashView;
        [SerializeField] private WeaponConfig m_weaponConfig;
        [SerializeField] private UnityEngine.Camera m_camera;
        [SerializeField] private ProjectileView m_projectileView;
    }
}