#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace ScriptableObjectArchitecture
{
    /// <summary>
    /// Project and user preferences for the SOArchitecture library.
    /// It is in the runtime assembly so that editor-only debug features (gizmos, stack traces) can run in Play mode.
    /// </summary>
    public static class SOArchitecturePreferences
    {
        /// <summary>
        /// Returns true if debug features should be enabled, otherwise false.
        /// </summary>
        public static bool IsDebugEnabled
        {
            // Cached: this is read on every event raise, and EditorPrefs is a registry read on Windows.
            get
            {
                if (!_isDebugEnabled.HasValue)
                {
                    _isDebugEnabled = GetBoolPref(ENABLE_DEBUG_PREF, ENABLE_DEBUG_DEFAULT);
                }

                return _isDebugEnabled.Value;
            }
        }

        /// <summary>
        /// Returns true if Gizmos should be enabled, otherwise false.
        /// </summary>
        public static bool AreGizmosEnabled
        {
            // Cached: this is read on every gizmo draw of every listener.
            get
            {
                if (!_areGizmosEnabled.HasValue)
                {
                    _areGizmosEnabled = GetBoolPref(DRAW_EVENT_GIZMOS_PREF, DRAW_EVENT_GIZMOS_DEFAULT);
                }

                return _areGizmosEnabled.Value;
            }
        }

        private static bool? _isDebugEnabled;
        private static bool? _areGizmosEnabled;

        // UI
        private const string PREFERENCES_TITLE_PATH = "Preferences/SOArchitecture";
        private const string PROJECT_TITLE_PATH = "Project/SOArchitecture";

        private const string USER_PREFERENCES_HEADER = "User Preferences";
        private const string PROJECT_REFERENCES_HEADER = "Project Preferences";

        private const string CODE_GEN_DIRECTORY_LABEL = "Code Generation Output Directory";
        private const string CODE_GEN_DIRECTORY_DESCRIPTION = "The directory where the output of code generation will write to.";

        private const string ALLOW_OVERWRITE_LABEL = "Allow Code Generation to Overwrite";
        private const string ALLOW_OVERWRITE_DESCRIPTION = "Allow newly generated code files to overwrite existing ones.";

        private const string ASSET_MENU_ORDER_LABEL = "Create Asset Menu Order";
        private const string ASSET_MENU_ORDER_DESCRIPTION = "This determines the order in which the CreateAsset Context Menu will be placed into.";

        private static readonly GUILayoutOption _maxWidth;

#if UNITY_2018_3_OR_NEWER
        // Searchable Fields
        private static readonly string[] _keywords =
        {
            "Scriptable",
            "Architecture"
        };
#endif

        // User Editor Preferences
        private const string DRAW_EVENT_GIZMOS_PREF = "SOArchitecture.DrawEventGizmoos";
        private const string ENABLE_DEBUG_PREF = "SOArchitecture.EnableDebug";

        private const bool DRAW_EVENT_GIZMOS_DEFAULT = true;
        private const bool ENABLE_DEBUG_DEFAULT = false;

        static SOArchitecturePreferences()
        {
            _maxWidth = GUILayout.MaxWidth(200f);
        }

#if UNITY_2018_3_OR_NEWER
        [SettingsProvider]
        private static SettingsProvider CreateProjectPreferenceSettingsProvider()
        {
            return new SettingsProvider(PROJECT_TITLE_PATH, SettingsScope.Project)
            {
                guiHandler = DrawProjectGUI,
                keywords = _keywords
            };
        }

        [SettingsProvider]
        private static SettingsProvider CreatePersonalPreferenceSettingsProvider()
        {
            return new SettingsProvider(PREFERENCES_TITLE_PATH, SettingsScope.User)
            {
                guiHandler = DrawPersonalPrefsGUI,
                keywords = _keywords
            };
        }
#endif
        private static void DrawAllGUI()
        {
            DrawProjectGUI();
            DrawPersonalPrefsGUI();
        }

        private static void DrawProjectGUI(string value = "")
        {
            EditorGUILayout.LabelField(PROJECT_REFERENCES_HEADER, EditorStyles.boldLabel);

            SOArchitecture_Settings settings = SOArchitecture_Settings.Instance;

            GUI.changed = false;

            EditorGUILayout.HelpBox(CODE_GEN_DIRECTORY_DESCRIPTION, MessageType.Info);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(new GUIContent(CODE_GEN_DIRECTORY_LABEL), _maxWidth);
                var directory = EditorGUILayout.TextField(settings.CodeGenerationTargetDirectory);
                settings.CodeGenerationTargetDirectory = directory;
            }

            EditorGUILayout.HelpBox(ALLOW_OVERWRITE_DESCRIPTION, MessageType.Info);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(new GUIContent(ALLOW_OVERWRITE_LABEL), _maxWidth);
                var newOverwrite = EditorGUILayout.Toggle(settings.CodeGenerationAllowOverwrite);
                settings.CodeGenerationAllowOverwrite = newOverwrite;
            }

            EditorGUILayout.HelpBox(ASSET_MENU_ORDER_DESCRIPTION, MessageType.Info);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(ASSET_MENU_ORDER_LABEL, _maxWidth);
                var newMenuOrder = EditorGUILayout.IntField(settings.DefaultCreateAssetMenuOrder);
                settings.DefaultCreateAssetMenuOrder = newMenuOrder;
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(settings);
            }
        }

        private static void DrawPersonalPrefsGUI(string value = "")
        {
            EditorGUILayout.LabelField(USER_PREFERENCES_HEADER, EditorStyles.boldLabel);

            var drawEventPref = GetBoolPref(DRAW_EVENT_GIZMOS_PREF, DRAW_EVENT_GIZMOS_DEFAULT);

            GUI.changed = false;
            drawEventPref = EditorGUILayout.Toggle("Draw Event Gizmo", drawEventPref);
            if (GUI.changed)
            {
                EditorPrefs.SetBool(DRAW_EVENT_GIZMOS_PREF, drawEventPref);
                _areGizmosEnabled = drawEventPref;
            }

            EditorGUILayout.HelpBox("This will enable debug features for troubleshooting purposes such as game events collecting stack traces. This will decrease performance in-editor.", MessageType.Info);
            var enableDebugPref = GetBoolPref(ENABLE_DEBUG_PREF, ENABLE_DEBUG_DEFAULT);

            GUI.changed = false;
            enableDebugPref = EditorGUILayout.Toggle("Enable Debug", enableDebugPref);
            if (GUI.changed)
            {
                EditorPrefs.SetBool(ENABLE_DEBUG_PREF, enableDebugPref);
                _isDebugEnabled = enableDebugPref;
            }
        }

        /// <summary>
        /// Returns the bool preference. If it does not exist, sets it to the default value first.
        /// </summary>
        private static bool GetBoolPref(string key, bool defaultValue)
        {
            if (!EditorPrefs.HasKey(key))
            {
                EditorPrefs.SetBool(key, defaultValue);
            }

            return EditorPrefs.GetBool(key);
        }
    }
}

#endif
