using Platformer.Core;
using Platformer.Mechanics;
using System;

namespace Platformer.Gameplay
{
    /// <summary>
    /// Fired when the health component on an enemy has a hitpoint value of  0.
    /// </summary>
    /// <typeparam name="EnemyDeath"></typeparam>
    public class EnemyDeath : Simulation.Event<EnemyDeath>
    {
        public EnemyController enemy;
        private FMODUnity.StudioEventEmitter emitter;
        void Awake()
        {
            emitter = (FMODUnity.StudioEventEmitter)GetComponent<FMODUnity.StudioEventEmitter>();
        }

        private object GetComponent<T>()
        {
            throw new NotImplementedException();
        }

        public override void Execute()
        {
            enemy._collider.enabled = false;
            enemy.control.enabled = false;
            if (enemy._audio && enemy.ouch)
                emitter.Play();
            if (emitter != null)
            {
                emitter.Play();
            }


        }
    }
}