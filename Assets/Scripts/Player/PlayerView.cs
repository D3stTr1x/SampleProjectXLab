using TopDownSample.Movement;
using UnityEngine;

namespace TopDownSample.Player
{
    public class PlayerView: MonoBehaviour
    
    {
        public Transform Muzzle => m_muzzle;
        public PlayerMovementView playerMovementView => m_playerMovementView;
        [SerializeField] private Transform m_muzzle;
        [SerializeField] private PlayerMovementView m_playerMovementView;
    }
}