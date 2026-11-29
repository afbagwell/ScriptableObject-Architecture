using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Type = System.Type;

namespace ScriptableObjectArchitecture.Editor
{
    public static class SOArchitecture_EditorUtility
    {
        /// <summary>
        /// A debug <see cref="GUIStyle"/> that allows for identification of EditorGUI Rect issues.
        /// </summary>
        [System.Obsolete("DebugStyle is not used. It will be removed in a future version.")]
        public static GUIStyle DebugStyle => _debugStyle ??= CreateDebugStyle();
        private const float DebugStyleBackgroundAlpha = 0.33f;

        private static GUIStyle _debugStyle;
        private static PropertyDrawerGraph _propertyDrawerGraph;
        private static BindingFlags _fieldBindingsFlag = BindingFlags.Instance | BindingFlags.NonPublic;

        private static GUIStyle CreateDebugStyle()
        {
            Color debugColor = Color.magenta;
            debugColor.a = DebugStyleBackgroundAlpha;

            var style = new GUIStyle();
            style.normal.background = CreateTexture(2, 2, debugColor);

            return style;
        }

        /// <summary>
        /// Converts the entire rect of a <see cref="UnityEditorInternal.ReorderableList"/> element into a rect used for displaying a field
        /// </summary>
        public static Rect GetReorderableListElementFieldRect(Rect elementRect)
        {
            elementRect.height = EditorGUIUtility.singleLineHeight;
            elementRect.y++;

            return elementRect;
        }
        [System.Obsolete("MultiLine has no effect. SupportsMultiLine will be removed in a future version.")]
        public static bool SupportsMultiLine(Type type)
        {
            return type.GetCustomAttributes(typeof(MultiLine), true).Length > 0;
        }
        public static bool HasPropertyDrawer(Type type)
        {
            if (HasBuiltinPropertyDrawer(type))
            {
                return true;
            }

            // Static, so a script reload (the only way drawers change) rebuilds it.
            if (_propertyDrawerGraph == null)
            {
                _propertyDrawerGraph = new PropertyDrawerGraph();
            }

            return _propertyDrawerGraph.HasPropertyDrawer(type);
        }
        private static bool HasBuiltinPropertyDrawer(Type type)
        {
            if (type.IsPrimitive || type == typeof(string) || IsFromUnityAssembly(type))
            {
                return true;
            }

            return false;
        }
        private static bool IsFromUnityAssembly(Type type)
        {
            return type.Assembly == typeof(GameObject).Assembly;
        }
        private static Texture2D CreateTexture(int width, int height, Color col)
        {
            var pix = new Color[width * height];
            for (int i = 0; i < pix.Length; ++i)
            {
                pix[i] = col;
            }
            var result = new Texture2D(width, height);
            result.SetPixels(pix);
            result.Apply();
            return result;
        }

        /// <summary>
        /// All types that have a custom property drawer, from all loaded assemblies (TypeCache). This includes drawers in packages and in assembly definitions.
        /// </summary>
        private class PropertyDrawerGraph
        {
            private readonly HashSet<Type> _supportedTypes = new();
            private readonly List<Type> _supportedInheritedTypes = new();

            public PropertyDrawerGraph()
            {
                FieldInfo typeField = typeof(CustomPropertyDrawer).GetField("m_Type", _fieldBindingsFlag);
                FieldInfo useForChildrenField = typeof(CustomPropertyDrawer).GetField("m_UseForChildren", _fieldBindingsFlag);

                foreach (Type drawer in TypeCache.GetTypesWithAttribute<CustomPropertyDrawer>())
                {
                    foreach (CustomPropertyDrawer attribute in drawer.GetCustomAttributes(typeof(CustomPropertyDrawer), false))
                    {
                        var targetType = (Type)typeField.GetValue(attribute);

                        if ((bool)useForChildrenField.GetValue(attribute))
                        {
                            _supportedInheritedTypes.Add(targetType);
                        }
                        else
                        {
                            _supportedTypes.Add(targetType);
                        }
                    }
                }
            }

            public bool HasPropertyDrawer(Type type)
            {
                if (_supportedTypes.Contains(type))
                {
                    return true;
                }

                foreach (Type inheritedSupportedType in _supportedInheritedTypes)
                {
                    if (type == inheritedSupportedType || type.IsSubclassOf(inheritedSupportedType))
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }
}