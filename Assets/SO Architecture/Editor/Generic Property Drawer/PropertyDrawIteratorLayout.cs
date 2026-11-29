using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace ScriptableObjectArchitecture.Editor
{
    public class PropertyDrawIteratorLayout : BasePropertyDrawIterator
    {
        public PropertyDrawIteratorLayout(SerializedProperty property, bool drawLabel) : base(property, drawLabel)
        {
        }

        protected override void DrawPropertyWithLabel()
        {
            EditorGUILayout.PropertyField(_iterator);
        }
        protected override void DrawProperty()
        {
            EditorGUILayout.PropertyField(_iterator, GUIContent.none);
        }
    }
}
