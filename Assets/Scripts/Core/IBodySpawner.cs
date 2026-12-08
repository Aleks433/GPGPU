using UnityEngine;

namespace Core
{
    /// <summary>
    /// Contract to generate a new physics body (data and visual object)
    /// </summary>
    public interface IBodySpawner
    {
        /// <summary>
        /// Creates a new PhysicsBody object and its visual representation, as a child of parent
        /// </summary>
        PhysicsBody Spawn(BodyType type, Transform parent);
    }

}
