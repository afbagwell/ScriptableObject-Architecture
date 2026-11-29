using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScriptableObjectArchitecture.Tests
{
    // Core Variable behavior: read-only, clamping, and raising only on change.
    public class VariableSetValueTests
    {
        private IntVariable _variable;

        [TearDown]
        public void TearDown()
        {
            if (_variable != null)
            {
                Object.DestroyImmediate(_variable);
            }
        }

        [Test]
        public void ReadOnly_RejectsWrite_AndWarns()
        {
            _variable = TestVariables.CreateInt(5, readOnly: true);
            LogAssert.Expect(LogType.Warning, new Regex("readonly"));

            _variable.Value = 9;

            Assert.AreEqual(5, _variable.Value);
        }

        [Test]
        public void Clamped_KeepsValueInsideRange()
        {
            _variable = TestVariables.CreateInt(5, clamped: true, min: 0, max: 10);

            _variable.Value = 50;
            Assert.AreEqual(10, _variable.Value);

            _variable.Value = -3;
            Assert.AreEqual(0, _variable.Value);

            _variable.Value = 7;
            Assert.AreEqual(7, _variable.Value);
        }

        [Test]
        public void Raises_OnlyWhenValueChanges()
        {
            _variable = TestVariables.CreateInt(5);
            _variable.OnEnable();
            int actionCalls = 0;
            int lastTyped = -1;
            _variable.AddListener(() => actionCalls++);
            _variable.AddListener((int v) => lastTyped = v);

            _variable.Value = 5;
            Assert.AreEqual(0, actionCalls, "Same value must not raise");

            _variable.Value = 6;
            Assert.AreEqual(1, actionCalls);
            Assert.AreEqual(6, lastTyped);

            _variable.Value = 6;
            Assert.AreEqual(1, actionCalls, "Same value must not raise");
        }
    }
}
