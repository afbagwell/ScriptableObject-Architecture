using System;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class SceneInfoEvent : UnityEvent<SceneInfo> { }

    /// <summary>
    /// A constant variable. Its scene values are set in the Editor when a <see cref="UnityEditor.SceneAsset"/> is assigned to it.
    /// </summary>
    [CreateAssetMenu(
        fileName = "SceneVariable.asset",
        menuName = SOArchitecture_Utility.ADVANCED_VARIABLE_SUBMENU + "Scene",
        order = 120)]
    public sealed class SceneVariable : BaseVariable<SceneInfo, SceneInfoEvent>
    {
        /// <summary>
        /// Returns the <see cref="SceneInfo"/> of this instance.
        /// </summary>
        public override SceneInfo Value
        {
            get { return _value; }
        }

        public override bool ReadOnly
        {
            get
            {
                // A scene variable is a constant that is set only in the Editor, never at runtime.
                return true;
            }
        }
    }

    [Serializable]
    [MultiLine]
    public sealed class SceneInfo : ISerializationCallbackReceiver
    {
        /// <summary>
        /// Returns the fully-qualified name of the scene.
        /// </summary>
        public string SceneName
        {
            get { return _sceneName; }
        }

        /// <summary>
        /// Returns the build index of the scene, as used by SceneManager.LoadScene. Disabled scenes in the build settings are not counted. If the scene is not in the build settings, returns -1.
        /// </summary>
        public int SceneIndex
        {
            get { return _sceneIndex; }
            internal set { _sceneIndex = value; }
        }

        /// <summary>
        /// Returns true if the scene is present in the build settings, otherwise false.
        /// </summary>
        public bool IsSceneInBuildSettings
        {
            get { return _sceneIndex != -1; }
        }

        /// <summary>
        /// Returns true if the scene is enabled in the build settings, otherwise false.
        /// </summary>
        public bool IsSceneEnabled
        {
            get { return _isSceneEnabled; }
            internal set { _isSceneEnabled = value; }
        }

        #if UNITY_EDITOR
        internal UnityEditor.SceneAsset Scene
        {
            get { return UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(_sceneName); }
        }
        #endif

        #pragma warning disable 0649

        [SerializeField]
        private string _sceneName;

        [SerializeField]
        private int _sceneIndex;

        [SerializeField]
        private bool _isSceneEnabled;

        #pragma warning restore 0649

        public SceneInfo()
        {
            _sceneIndex = -1;
        }

        #region ISerializationCallbackReceiver

        public void OnBeforeSerialize()
        {
            #if UNITY_EDITOR
            if (Scene != null)
            {
                var sceneAssetPath = UnityEditor.AssetDatabase.GetAssetPath(Scene);
                var sceneAssetGUID = UnityEditor.AssetDatabase.AssetPathToGUID(sceneAssetPath);
                var scenes = UnityEditor.EditorBuildSettings.scenes;

                // The build index counts only enabled scenes.
                SceneIndex = -1;
                var buildIndex = 0;
                for (var i = 0; i < scenes.Length; i++)
                {
                    if (scenes[i].guid.ToString() == sceneAssetGUID)
                    {
                        SceneIndex = buildIndex;
                        IsSceneEnabled = scenes[i].enabled;
                        break;
                    }
                    if (scenes[i].enabled)
                        buildIndex++;
                }
            }
            #endif
        }

        public void OnAfterDeserialize(){}

        #endregion
    }
}
