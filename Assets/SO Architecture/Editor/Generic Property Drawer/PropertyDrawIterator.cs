using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace ScriptableObjectArchitecture.Editor
{
    public class PropertyDrawIterator : BasePropertyDrawIterator
    {
        public PropertyDrawIterator(Rect rect, SerializedProperty property, bool drawLabel) : base(property, drawLabel)
        {
            _rect = rect;
            _rect.height = EditorGUIUtility.singleLineHeight;
        }

        private Rect _rect;

        public override void Draw()
        {
            base.Draw();

            MoveRectDownOneLine();
        }

        protected override void DrawPropertyWithLabel()
        {
            EditorGUI.PropertyField(_rect, _iterator);
        }
        protected override void DrawProperty()
        {
            EditorGUI.PropertyField(_rect, _iterator, GUIContent.none);
        }

        private void MoveRectDownOneLine()
        {
            _rect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
        }
    }
}
