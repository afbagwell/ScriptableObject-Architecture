using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScriptableObjectArchitecture.Tests
{
    internal static class TestVariables
    {
        /// <summary>
        /// Creates an IntVariable and sets its private serialized fields through SerializedObject.
        /// </summary>
        public static IntVariable CreateInt(int value, bool readOnly = false, bool useDefault = false, int defaultValue = 0,
            bool clamped = false, int min = 0, int max = 0)
        {
            IntVariable variable = ScriptableObject.CreateInstance<IntVariable>();
            var so = new SerializedObject(variable);
            so.FindProperty("_value").intValue = value;
            so.FindProperty("_readOnly").boolValue = readOnly;
            so.FindProperty("_useDefaultValue").boolValue = useDefault;
            so.FindProperty("_defaultValue").intValue = defaultValue;
            so.FindProperty("_isClamped").boolValue = clamped;
            so.FindProperty("_minClampedValue").intValue = min;
            so.FindProperty("_maxClampedValue").intValue = max;
            so.ApplyModifiedPropertiesWithoutUndo();
            return variable;
        }
    }

    // Read-only blocks writes from game code, but not the variable's own upkeep.
    public class ReadOnlyVariableTests
    {
        [Test]
        public void ReadOnlyVariable_ResetsToDefault_WithoutWarning()
        {
            IntVariable variable = TestVariables.CreateInt(5, readOnly: true, useDefault: true, defaultValue: 42);
            try
            {
                variable.OnEnable();

                Assert.AreEqual(42, variable.Value);
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                Object.DestroyImmediate(variable);
            }
        }

        [Test]
        public void ReadOnlyVariable_OnValidate_DoesNotWarn()
        {
            IntVariable variable = TestVariables.CreateInt(5, readOnly: true);
            try
            {
                variable.OnValidate();

                Assert.AreEqual(5, variable.Value);
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                Object.DestroyImmediate(variable);
            }
        }

        [Test]
        public void SceneVariable_RejectsWrites()
        {
            SceneVariable variable = ScriptableObject.CreateInstance<SceneVariable>();
            try
            {
                SceneInfo before = variable.Value;
                LogAssert.Expect(LogType.Warning, new Regex("readonly"));

                variable.Value = new SceneInfo();

                Assert.AreSame(before, variable.Value);
            }
            finally
            {
                Object.DestroyImmediate(variable);
            }
        }
    }
}
