using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Type = System.Type;

namespace ScriptableObjectArchitecture.Editor
{
    [CustomPropertyDrawer(typeof(BaseReference), true)]
    public sealed class BaseReferenceDrawer : PropertyDrawer
    {
        /// <summary>
        /// Options to display in the popup to select constant or variable.
        /// </summary>
        private static readonly string[] _popupOptions =
        {
            "Use Constant",
            "Use Variable"
        };

        private const float MultilineThreshold = 20;

        // Property Names
        private const string CONSTANT_VALUE_PROPERTY_NAME = "_constantValue";
        private const string USE_CONSTANT_VALUE_PROPERTY_NAME = "_useConstant";

        // Unity keeps one drawer per field, so fieldInfo and the value type do not change.
        private Type ValueType => _valueType ??= BaseReferenceHelper.GetValueType(fieldInfo);

        private Type _valueType;
        private SerializedProperty _useConstant;
        private SerializedProperty _constantValue;
        private SerializedProperty _variable;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            _useConstant = property.FindPropertyRelative("_useConstant");
            _constantValue = property.FindPropertyRelative("_constantValue");
            _variable = property.FindPropertyRelative("_variable");

            int oldIndent = ResetIndent();

            Rect fieldRect = DrawLabel(position, property, label);
            Rect valueRect = DrawField(position, fieldRect);
            DrawValue(position, valueRect);

            EndIndent(oldIndent);

            property.serializedObject.ApplyModifiedProperties();
        }
        private bool IsConstantValueMultiline(SerializedProperty property)
        {
            return GenericPropertyDrawer.GetHeight(property, ValueType) > MultilineThreshold;
        }
        private Rect DrawLabel(Rect position, SerializedProperty property, GUIContent label)
        {
            return EditorGUI.PrefixLabel(position, label);
        }
        private Rect DrawField(Rect position, Rect fieldRect)
        {
            Rect buttonRect = GetPopupButtonRect(fieldRect);
            Rect valueRect = GetValueRect(fieldRect, buttonRect);

            int result = DrawPopupButton(buttonRect, _useConstant.boolValue ? 0 : 1);
            _useConstant.boolValue = result == 0;

            return valueRect;
        }
        private void DrawValue(Rect position, Rect valueRect)
        {
            if (_useConstant.boolValue)
            {
                DrawGenericPropertyField(position, valueRect);
            }
            else
            {
                EditorGUI.PropertyField(valueRect, _variable, GUIContent.none);
            }
        }
        private void DrawGenericPropertyField(Rect position, Rect valueRect)
        {
            if (IsConstantValueMultiline(_constantValue))
            {
                using (new EditorGUI.IndentLevelScope())
                {
                    position.y += EditorGUIUtility.singleLineHeight;
                    position.height = GenericPropertyDrawer.GetHeight(_constantValue, ValueType);

                    GenericPropertyDrawer.DrawPropertyDrawer(position, _constantValue, ValueType);
                }
            }
            else
            {
                GenericPropertyDrawer.DrawPropertyDrawer(valueRect, _constantValue, ValueType, false);
            }
        }
        private int ResetIndent()
        {
            // PrefixLabel applies the indent, so set the indent level to 0 and return the old one.
            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            return indent;
        }
        private void EndIndent(int indent)
        {
            EditorGUI.indentLevel = indent;
        }
        private int DrawPopupButton(Rect rect, int value)
        {
            return EditorGUI.Popup(rect, value, _popupOptions, Styles.PopupStyle);
        }
        private Rect GetValueRect(Rect fieldRect, Rect buttonRect)
        {
            var valueRect = new Rect(fieldRect);
            valueRect.x += buttonRect.width;
            valueRect.width -= buttonRect.width;

            return valueRect;
        }
        private Rect GetPopupButtonRect(Rect fieldrect)
        {
            var buttonRect = new Rect(fieldrect);
            buttonRect.yMin += Styles.PopupStyle.margin.top;
            buttonRect.width = Styles.PopupStyle.fixedWidth + Styles.PopupStyle.margin.right;
            buttonRect.height = Styles.PopupStyle.fixedHeight + Styles.PopupStyle.margin.top;

            return buttonRect;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            SerializedProperty useConstant = property.FindPropertyRelative(USE_CONSTANT_VALUE_PROPERTY_NAME);
            SerializedProperty constantValue = property.FindPropertyRelative(CONSTANT_VALUE_PROPERTY_NAME);

            if (useConstant.boolValue)
            {
                if (IsConstantValueMultiline(constantValue))
                {
                    return GenericPropertyDrawer.GetHeight(constantValue, ValueType) + EditorGUIUtility.singleLineHeight;
                }
                else
                {
                    return EditorGUIUtility.singleLineHeight;
                }
            }

            return EditorGUIUtility.singleLineHeight;
        }

        private static class Styles
        {
            static Styles()
            {
                PopupStyle = new GUIStyle(GUI.skin.GetStyle("PaneOptions"))
                {
                    imagePosition = ImagePosition.ImageOnly,
                };
            }

            public static GUIStyle PopupStyle { get; set; }
        }
    }
}