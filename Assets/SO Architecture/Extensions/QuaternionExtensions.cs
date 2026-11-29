using UnityEngine;

namespace ScriptableObjectArchitecture
{
    /// <summary>
    /// Internal extension methods for <see cref="Quaternion"/>.
    /// </summary>
    internal static class QuaternionExtensions
    {
        /// <summary>
        /// Returns a <see cref="Vector4"/> with the same component values as this <see cref="Quaternion"/>.
        /// </summary>
        public static Vector4 ToVector4(this Quaternion quaternion)
        {
            return new Vector4(quaternion.x, quaternion.y, quaternion.z, quaternion.w);
        }
    }
}