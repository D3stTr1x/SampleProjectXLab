using TopDownSample.States.Interfaces;
using UnityEngine;
using UnityEngine.AI;
using TopDownSample.Movement;

namespace TopDownSample.Player
{
    public class PlayerSampleController : IController
    {
        private readonly Transform m_spawnPoint;
        private readonly PlayerView m_playerView;
        

        private PlayerMovementView m_currentPlayerMovement;

        public PlayerSampleController(
            Transform spawnPoint, 
            PlayerView m_playerView)
        {
            m_spawnPoint = spawnPoint;
            this.m_playerView = m_playerView;
            
        }

        public void Enter()
        {
            Vector3 position = m_spawnPoint.position;
            if(NavMesh.SamplePosition(m_spawnPoint.position, out NavMeshHit hit, 1000f, UnityEngine.AI.NavMesh.AllAreas))
            {
               position = hit.position;
            }
            else
            {
                Debug.LogError("No player spawn point");
            }

            m_playerView.transform.SetPositionAndRotation(position, Quaternion.identity);
            m_playerView.gameObject.SetActive(true);
        }

        public void Exit()
        {
           
            m_playerView.gameObject.SetActive(false);
        }
    }
}