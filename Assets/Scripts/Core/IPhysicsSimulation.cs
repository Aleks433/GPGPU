using System;
using System.Collections.Generic;

namespace Core
{
    /// <summary>
    /// Common contract for any physics simulation implementation (either CPU or GPU)
    /// PhysicsDemo depends only on this interface. Both implementations are interchangeable
    /// and a third implementation could be added without changing PhysicsDemo.
    /// </summary>
    public interface IPhysicsSimulation : IDisposable
    {
        string Name { get; }
        List<PhysicsBody> Bodies { get; }
        int SleepingCount { get; }
        void AddBody(PhysicsBody body);
        void Clear();
        void Step(float dt);
        void Kick(float speed);
    }

}
