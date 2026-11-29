using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace ScriptableObjectArchitecture.Editor
{
    public abstract class BasePropertyDrawIterator : PropertyIterator, IPropertyDrawIterator
    {
        public BasePropertyDrawIterator(SerializedProperty property, bool drawLabel) : base(property)
        {
            _drawLabel = drawLabel;
            _startIndentLevel = EditorGUI.indentLevel;
            _startDepth = _iterator.depth;
        }

        protected readonly bool _drawLabel;
        protected readonly int _startIndentLevel;
        protected readonly int _startDepth;

        protected abstract void DrawProperty();
        protected abstract void DrawPropertyWithLabel();

        public virtual void Draw()
        {
            EditorGUI.indentLevel = GetIndent(_iterator.depth);

            if (IsCustom(_iterator))
            {
                if (_drawLabel)
                {
                    DrawPropertyWithLabel();
                }
                else
                {
                    DrawProperty();
                }
            }
            else
            {
                if (_drawLabel)
                {
                    DrawPropertyWithLabel();
                }
                else
                {
                    DrawProperty();
                }
            }
        }
        public override void End()
        {
            base.End();

            EditorGUI.indentLevel = _startIndentLevel;
        }
        private int GetIndent(int depth)
        {
            return _startIndentLevel + (depth - _startDepth);
        }
        private bool IsCustom(SerializedProperty property)
        {
            return property.propertyType == SerializedPropertyType.Generic;
        }
    }
}
