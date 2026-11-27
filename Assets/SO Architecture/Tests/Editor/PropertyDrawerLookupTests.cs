using System;
using NUnit.Framework;
using ScriptableObjectArchitecture.Editor;
using UnityEditor;

namespace ScriptableObjectArchitecture.Tests
{
    // Fix 7: drawers are found through TypeCache, in any assembly.
    public class PropertyDrawerLookupTests
    {
        [Serializable] public class DrawnType { }
        [Serializable] public class DrawnBase { }
        [Serializable] public class DrawnChild : DrawnBase { }
        [Serializable] public class UndrawnType { }

        [CustomPropertyDrawer(typeof(DrawnType))]
        private class DrawnTypeDrawer : PropertyDrawer { }

        [CustomPropertyDrawer(typeof(DrawnBase), true)]
        private class DrawnBaseDrawer : PropertyDrawer { }

        [Test]
        public void FindsDrawerForExactType()
        {
            Assert.IsTrue(SOArchitecture_EditorUtility.HasPropertyDrawer(typeof(DrawnType)));
        }

        [Test]
        public void FindsChildrenDrawer_ForTheTypeAndItsSubclasses()
        {
            Assert.IsTrue(SOArchitecture_EditorUtility.HasPropertyDrawer(typeof(DrawnBase)));
            Assert.IsTrue(SOArchitecture_EditorUtility.HasPropertyDrawer(typeof(DrawnChild)));
        }

        [Test]
        public void FindsThePackagesOwnReferenceDrawer()
        {
            Assert.IsTrue(SOArchitecture_EditorUtility.HasPropertyDrawer(typeof(FloatReference)));
        }

        [Test]
        public void ReportsNoDrawer_WhenThereIsNone()
        {
            Assert.IsFalse(SOArchitecture_EditorUtility.HasPropertyDrawer(typeof(UndrawnType)));
        }
    }
}
