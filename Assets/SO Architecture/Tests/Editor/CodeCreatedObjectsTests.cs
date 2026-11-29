using NUnit.Framework;
using UnityEngine;

namespace ScriptableObjectArchitecture.Tests
{
    // Variables and listeners made from code (not loaded from disk) work on first use.
    public class CodeCreatedObjectsTests
    {
        [Test]
        public void VariableFromCreateInstance_RaisesItsEvent()
        {
            IntVariable variable = ScriptableObject.CreateInstance<IntVariable>();
            try
            {
                int received = 0;
                variable.AddListener((int value) => received = value);

                variable.Value = 5;

                Assert.AreEqual(5, received);
            }
            finally
            {
                Object.DestroyImmediate(variable);
            }
        }

        [Test]
        public void ListenersFromAddComponent_RespondWithoutThrowing()
        {
            var go = new GameObject("SOA test listener");
            try
            {
                Assert.DoesNotThrow(() => go.AddComponent<GameEventListener>().OnEventRaised());
                Assert.DoesNotThrow(() => go.AddComponent<IntGameEventListener>().OnEventRaised(3));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
