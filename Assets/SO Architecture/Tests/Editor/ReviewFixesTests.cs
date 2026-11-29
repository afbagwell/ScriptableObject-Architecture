using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScriptableObjectArchitecture.Tests
{
    // Raise must survive a listener that removes other listeners.
    public class RaiseWhileListenersChangeTests
    {
        private class Listener : IGameEventListener
        {
            public System.Action OnRaised;
            public int Calls;
            public void OnEventRaised() { Calls++; OnRaised?.Invoke(); }
        }
        private class TypedListener : IGameEventListener<int>
        {
            public System.Action OnRaised;
            public int Calls;
            public void OnEventRaised(int value) { Calls++; OnRaised?.Invoke(); }
        }

        [Test]
        public void Raise_ListenerRemovesTwoOthers_DoesNotThrowAndActionsStillRun()
        {
            GameEvent evt = ScriptableObject.CreateInstance<GameEvent>();
            var a = new Listener();
            var b = new Listener();
            var c = new Listener();
            evt.AddListener(a);
            evt.AddListener(b);
            evt.AddListener(c);
            // c is called first (loop runs from the end) and removes the two before it.
            c.OnRaised = () => { evt.RemoveListener(a); evt.RemoveListener(b); };
            bool actionRan = false;
            evt.AddListener(() => actionRan = true);

            try
            {
                Assert.DoesNotThrow(() => evt.Raise());
                Assert.IsTrue(actionRan, "Action after the listeners should still run");
                Assert.AreEqual(1, c.Calls, "Each listener runs at most once per raise");
                Assert.AreEqual(0, a.Calls + b.Calls, "Listeners removed during the raise are skipped");
            }
            finally
            {
                Object.DestroyImmediate(evt);
            }
        }

        [Test]
        public void TypedRaise_ListenerRemovesTwoOthers_DoesNotThrowAndActionsStillRun()
        {
            IntGameEvent evt = ScriptableObject.CreateInstance<IntGameEvent>();
            var a = new TypedListener();
            var b = new TypedListener();
            var c = new TypedListener();
            evt.AddListener(a);
            evt.AddListener(b);
            evt.AddListener(c);
            c.OnRaised = () => { evt.RemoveListener(a); evt.RemoveListener(b); };
            int received = -1;
            evt.AddListener((int v) => received = v);

            try
            {
                Assert.DoesNotThrow(() => evt.Raise(7));
                Assert.AreEqual(7, received, "Typed action after the listeners should still run");
                Assert.AreEqual(1, c.Calls, "Each listener runs at most once per raise");
                Assert.AreEqual(0, a.Calls + b.Calls, "Listeners removed during the raise are skipped");
            }
            finally
            {
                Object.DestroyImmediate(evt);
            }
        }

        [Test]
        public void Raise_ListenerCallsRemoveAll_LaterListenersAreSkipped()
        {
            var evt = ScriptableObject.CreateInstance<IntGameEvent>();
            var a = new TypedListener();
            var b = new TypedListener();
            evt.AddListener(a);
            evt.AddListener(b);
            b.OnRaised = evt.RemoveAll;
            int actionCalls = 0;
            evt.AddListener((int v) => actionCalls++);

            try
            {
                evt.Raise(1);

                Assert.AreEqual(1, b.Calls);
                Assert.AreEqual(0, a.Calls, "Listener removed by RemoveAll during the raise");
                Assert.AreEqual(0, actionCalls, "Action removed by RemoveAll during the raise");
            }
            finally
            {
                Object.DestroyImmediate(evt);
            }
        }

        [Test]
        public void TypedRemoveAll_RemovesTypedAndUntypedListeners()
        {
            IntGameEvent evt = ScriptableObject.CreateInstance<IntGameEvent>();
            var typed = new TypedListener();
            var untyped = new Listener();
            int typedActionCalls = 0;
            int actionCalls = 0;
            evt.AddListener(typed);
            evt.AddListener(untyped);
            evt.AddListener((int v) => typedActionCalls++);
            evt.AddListener(() => actionCalls++);

            try
            {
                evt.RemoveAll();
                evt.Raise(1);

                Assert.AreEqual(0, typed.Calls, "Typed listener");
                Assert.AreEqual(0, untyped.Calls, "Untyped listener");
                Assert.AreEqual(0, typedActionCalls, "Typed action");
                Assert.AreEqual(0, actionCalls, "Untyped action");
            }
            finally
            {
                Object.DestroyImmediate(evt);
            }
        }
    }

    // A SceneVariable gives the scene's build index, which counts only enabled scenes.
    public class SceneVariableBuildIndexTests
    {
        private const string Folder = "Assets/SOA_SceneIndexTestTemp";
        private const string SourceScene = "Assets/SO Architecture/Examples/Scenes/Example #01 - References.unity";
        private const string DisabledScenePath = Folder + "/Disabled.unity";
        private const string EnabledScenePath = Folder + "/Enabled.unity";

        private EditorBuildSettingsScene[] _oldScenes;

        [SetUp]
        public void SetUp()
        {
            _oldScenes = EditorBuildSettings.scenes;
            AssetDatabase.CreateFolder("Assets", "SOA_SceneIndexTestTemp");
            Assert.IsTrue(AssetDatabase.CopyAsset(SourceScene, DisabledScenePath));
            Assert.IsTrue(AssetDatabase.CopyAsset(SourceScene, EnabledScenePath));
        }

        [TearDown]
        public void TearDown()
        {
            EditorBuildSettings.scenes = _oldScenes;
            AssetDatabase.DeleteAsset(Folder);
        }

        [Test]
        public void SceneIndex_SkipsDisabledScenesBeforeIt()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(DisabledScenePath, false),
                new EditorBuildSettingsScene(EnabledScenePath, true),
            };
            SceneVariable variable = ScriptableObject.CreateInstance<SceneVariable>();
            try
            {
                var so = new SerializedObject(variable);
                so.FindProperty("_value._sceneName").stringValue = EnabledScenePath;
                so.ApplyModifiedPropertiesWithoutUndo();

                variable.Value.OnBeforeSerialize();

                Assert.AreEqual(0, variable.Value.SceneIndex);
                Assert.IsTrue(variable.Value.IsSceneEnabled);
            }
            finally
            {
                Object.DestroyImmediate(variable);
            }
        }
    }

    // The typed Raise buttons work for subclasses of the built-in event and listener types.
    // The tests call the methods that the button calls, because GUI calls fail outside OnGUI.
    public class TypedRaiseButtonSubclassTests
    {
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

        private class DerivedObjectGameEvent : ObjectGameEvent
        {
        }

        private class DerivedObjectGameEventListener : ObjectGameEventListener
        {
        }

        [Test]
        public void TypedEventEditor_RaisesSubclassOfConcreteEvent()
        {
            var evt = ScriptableObject.CreateInstance<DerivedObjectGameEvent>();
            UnityEditor.Editor editor = UnityEditor.Editor.CreateEditor(evt);
            try
            {
                Object received = null;
                evt.AddListener((Object value) => received = value);

                ClickRaise(editor, evt);

                Assert.AreSame(evt, received);
            }
            finally
            {
                Object.DestroyImmediate(editor);
                Object.DestroyImmediate(evt);
            }
        }

        [Test]
        public void TypedListenerEditor_RaisesSubclassOfConcreteListener()
        {
            var go = new GameObject("SOA test listener");
            var listener = go.AddComponent<DerivedObjectGameEventListener>();
            UnityEditor.Editor editor = UnityEditor.Editor.CreateEditor(listener);
            try
            {
                Object received = null;
                var response = (ObjectUnityEvent)typeof(BaseGameEventListener<Object, ObjectGameEvent, ObjectUnityEvent>).GetField("_response", PrivateInstance).GetValue(listener);
                response.AddListener(value => received = value);

                ClickRaise(editor, go);

                Assert.AreSame(go, received);
            }
            finally
            {
                Object.DestroyImmediate(editor);
                Object.DestroyImmediate(go);
            }
        }

        private static void ClickRaise(UnityEditor.Editor editor, Object debugValue)
        {
            SerializedProperty property = editor.serializedObject.FindProperty("_debugValue");
            property.objectReferenceValue = debugValue;
            editor.serializedObject.ApplyModifiedPropertiesWithoutUndo();

            object value = editor.GetType().GetMethod("GetDebugValue", PrivateInstance).Invoke(editor, new object[] { property });
            editor.GetType().GetMethod("CallMethod", PrivateInstance).Invoke(editor, new[] { value });
        }
    }

    // Stack trace entries must not use the game's random number generator.
    public class StackTraceEntryIdTests
    {
        [Test]
        public void Create_DoesNotChangeUnityRandomSequence()
        {
            Random.State oldState = Random.state;
            try
            {
                Random.InitState(42);
                float expected = Random.value;

                Random.InitState(42);
                StackTraceEntry.Create();
                StackTraceEntry.Create(1);

                Assert.AreEqual(expected, Random.value);
            }
            finally
            {
                Random.state = oldState;
            }
        }

        [Test]
        public void Create_GivesEachEntryADifferentId()
        {
            Assert.AreNotEqual(StackTraceEntry.Create(), StackTraceEntry.Create());
        }
    }

    // The event inspector's Raise button works for event classes that users write.
    public class GameEventEditorTests
    {
        private class CustomGameEvent : GameEventBase
        {
        }

        [Test]
        public void Target_AcceptsCustomGameEventBaseSubclass()
        {
            var evt = ScriptableObject.CreateInstance<CustomGameEvent>();
            UnityEditor.Editor editor = UnityEditor.Editor.CreateEditor(evt);
            try
            {
                Assert.IsInstanceOf<ScriptableObjectArchitecture.Editor.GameEventEditor>(editor);
                PropertyInfo target = editor.GetType().GetProperty("Target", BindingFlags.Instance | BindingFlags.NonPublic);

                Assert.AreSame(evt, target.GetValue(editor));
            }
            finally
            {
                Object.DestroyImmediate(editor);
                Object.DestroyImmediate(evt);
            }
        }
    }

    // Stack traces are capped, and listeners respect the Enable Debug preference.
    public class StackTraceLimitTests
    {
        private const string DebugPref = "SOArchitecture.EnableDebug";
        private const int ExpectedMax = 100;

        private bool _hadPref;
        private bool _oldPref;

        [SetUp]
        public void SetUp()
        {
            _hadPref = EditorPrefs.HasKey(DebugPref);
            _oldPref = EditorPrefs.GetBool(DebugPref);
        }

        [TearDown]
        public void TearDown()
        {
            if (_hadPref)
            {
                EditorPrefs.SetBool(DebugPref, _oldPref);
            }
            else
            {
                EditorPrefs.DeleteKey(DebugPref);
            }

            SetCachedDebug(null);
        }

        private static void SetDebug(bool enabled)
        {
            EditorPrefs.SetBool(DebugPref, enabled);
            SetCachedDebug(enabled);
        }

        // The preference is cached, so keep the cache in step with EditorPrefs.
        private static void SetCachedDebug(bool? value)
        {
            FieldInfo cache = typeof(SOArchitecturePreferences)
                .GetField("_isDebugEnabled", BindingFlags.NonPublic | BindingFlags.Static);
            if (cache != null)
            {
                cache.SetValue(null, value);
            }
        }

        [Test]
        public void EventStackTraces_AreCapped_WhenDebugEnabled()
        {
            SetDebug(true);
            GameEvent evt = ScriptableObject.CreateInstance<GameEvent>();
            try
            {
                for (int i = 0; i < 250; i++)
                {
                    evt.Raise();
                }

                Assert.LessOrEqual(evt.StackTraces.Count, ExpectedMax);
                Assert.Greater(evt.StackTraces.Count, 0, "Debug is on, so traces should still be recorded");
            }
            finally
            {
                Object.DestroyImmediate(evt);
            }
        }

        [Test]
        public void ListenerStackTraces_AreNotRecorded_WhenDebugDisabled()
        {
            SetDebug(false);
            var go = new GameObject("SOA test listener");
            try
            {
                GameEventListener listener = go.AddComponent<GameEventListener>();
                var so = new SerializedObject(listener);
                so.FindProperty("_showDebugFields").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();

                listener.OnEventRaised();

                Assert.AreEqual(0, listener.StackTraces.Count);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }

    // Values changed in Play mode are restored when Play mode ends.
    // Assets are reloaded by path after every yield, because entering Play mode can reload scripts.
    public class PlayModeRestoreTests
    {
        private const string Folder = "Assets/SOA_PlayModeRestoreTestTemp";
        private const string VariablePath = Folder + "/Variable.asset";
        private const string CollectionPath = Folder + "/Collection.asset";

        // The Test Framework runs SetUp again after the script reload that entering Play mode causes.
        // So SetUp must not do its work again mid-test: the original settings are kept in SessionState (which survives the reload), and the assets are created only once.
        private const string OldEnabledKey = "SOArchitecture.Tests.OldEnterPlayModeOptionsEnabled";
        private const string OldOptionsKey = "SOArchitecture.Tests.OldEnterPlayModeOptions";

        [SetUp]
        public void SetUp()
        {
            if (SessionState.GetInt(OldEnabledKey, -1) == -1)
            {
                SessionState.SetInt(OldEnabledKey, EditorSettings.enterPlayModeOptionsEnabled ? 1 : 0);
                SessionState.SetInt(OldOptionsKey, (int)EditorSettings.enterPlayModeOptions);
            }

            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets", "SOA_PlayModeRestoreTestTemp");
            }

            IntVariable variable = AssetDatabase.LoadAssetAtPath<IntVariable>(VariablePath);
            if (variable == null)
            {
                variable = ScriptableObject.CreateInstance<IntVariable>();
                var so = new SerializedObject(variable);
                so.FindProperty("_value").intValue = 100;
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(variable, VariablePath);
            }

            IntCollection collection = AssetDatabase.LoadAssetAtPath<IntCollection>(CollectionPath);
            if (collection == null)
            {
                collection = ScriptableObject.CreateInstance<IntCollection>();
                collection.Add(1);
                collection.Add(2);
                AssetDatabase.CreateAsset(collection, CollectionPath);
            }

            AssetDatabase.SaveAssets();

            // In a real project the open scene references these assets, so they stay loaded across Play sessions.
            // Here nothing references them. Without this flag Unity can unload them and load them again from disk, which would hide the bug that this test checks for.
            variable.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            collection.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        }

        [TearDown]
        public void TearDown()
        {
            EditorSettings.enterPlayModeOptionsEnabled = SessionState.GetInt(OldEnabledKey, 0) == 1;
            EditorSettings.enterPlayModeOptions = (EnterPlayModeOptions)SessionState.GetInt(OldOptionsKey, 0);
            SessionState.EraseInt(OldEnabledKey);
            SessionState.EraseInt(OldOptionsKey);
            AssetDatabase.DeleteAsset(Folder);
        }

        [UnityTest]
        public IEnumerator Values_AreRestored_AfterPlayMode_WithDomainReload()
        {
            EditorSettings.enterPlayModeOptionsEnabled = false;
            return ChangeInPlayModeThenCheck();
        }

        [UnityTest]
        public IEnumerator Values_AreRestored_AfterPlayMode_WithoutDomainReload()
        {
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload | EnterPlayModeOptions.DisableSceneReload;
            return ChangeInPlayModeThenCheck();
        }

        private static IEnumerator ChangeInPlayModeThenCheck()
        {
            // Make sure both assets are loaded before play starts, as they would be in a real project.
            Assert.AreEqual(100, AssetDatabase.LoadAssetAtPath<IntVariable>(VariablePath).Value);
            Assert.AreEqual(2, AssetDatabase.LoadAssetAtPath<IntCollection>(CollectionPath).Count);

            yield return new EnterPlayMode();

            IntVariable variable = AssetDatabase.LoadAssetAtPath<IntVariable>(VariablePath);
            IntCollection collection = AssetDatabase.LoadAssetAtPath<IntCollection>(CollectionPath);
            Assert.AreEqual(100, variable.Value, "Play should start from the edit-mode value");
            variable.Value = 0;
            collection.Add(3);
            collection.Add(4);

            yield return new ExitPlayMode();

            variable = AssetDatabase.LoadAssetAtPath<IntVariable>(VariablePath);
            collection = AssetDatabase.LoadAssetAtPath<IntCollection>(CollectionPath);
            Assert.AreEqual(100, variable.Value, "Variable value from play mode leaked into edit mode");
            CollectionAssert.AreEqual(new[] { 1, 2 }, collection.ToArray(), "Collection items from play mode leaked into edit mode");
        }
    }
}
