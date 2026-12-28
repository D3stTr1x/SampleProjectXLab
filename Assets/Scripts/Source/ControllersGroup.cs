using System.Collections.Generic;
using TopDownSample.States.Interfaces;
using TopDownSample.Source.Interface;
using TopDownSample.Source;
namespace TopDownSample.Source
{
    public class ControllersGroup
    {
        private readonly List<IController> m_controllers = new List<IController>();
        public readonly List<ITickable> m_tickables = new List<ITickable>();

        public void Add(IController controller)
        {
            m_controllers.Add(controller);
            if (controller is ITickable tickable)
            {
                m_tickables.Add(tickable);
            }

        }

        public void Enter()
        {
            foreach (var controller in m_controllers)
                {
                controller.Enter();
                }
        }

        public void Exit()
        {
            foreach (var controller in m_controllers)
            {
                controller.Exit();
            }            
        }

        public void Tick()
        {
            foreach (var tickable in m_tickables)
            {
                tickable.Tick();
            }

        }
    }
}   