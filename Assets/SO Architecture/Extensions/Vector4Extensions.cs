using UnityEngine;

namespace ScriptableObjectArchitecture
{
    /// <summary>
    /// Internal extension methods for <see cref="Vector4"/>.
    /// </summary>
    internal static class Vector4Extensions
    {
        /// <summary>
        /// Returns a <see cref="Quaternion"/> with the same component values as this <see cref="Vector4"/>.
        /// </summary>
        public static Quaternion ToQuaternion(this Vector4 vector4)
        {
            return new Quaternion(vector4.x, vector4.y, vector4.z, vector4.w);
        }
    }
}
