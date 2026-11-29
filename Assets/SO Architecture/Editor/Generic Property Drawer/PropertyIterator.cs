using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace ScriptableObjectArchitecture.Editor
{
    public class PropertyIterator : IPropertyIterator
    {
        public PropertyIterator(SerializedProperty property)
        {
            _iterator = property.Copy();
            _endProperty = _iterator.GetEndProperty();

            if (_iterator.propertyType == SerializedPropertyType.Generic)
            {
                _iterator.NextVisible(true);
            }
        }

        protected readonly SerializedProperty _iterator;
        protected readonly SerializedProperty _endProperty;

        private bool _consumeChildren;
        private int _parentDepth;

        public virtual bool Next()
        {
            bool nextVisible = false;
            if (IsSingleLine(_iterator))
            {
                _parentDepth = _iterator.depth;
                nextVisible = _iterator.NextVisible(false);
            }
            else
            {
                nextVisible = _iterator.NextVisible(true);
            }

            if (!CanDraw())
            {
                return false;
            }

            if (nextVisible)
            {
                if (_iterator.propertyType == SerializedPropertyType.Generic)
                {
                    nextVisible = _iterator.NextVisible(true);
                }
            }

            return nextVisible && CanDraw();
        }
        public virtual void End()
        {
        }
        private void UpdateState(SerializedProperty property)
        {
            if (IsSingleLine(_iterator))
            {
                _parentDepth = _iterator.depth;
                _consumeChildren = true;
            }
        }
        private bool CanDraw()
        {
            return !SerializedProperty.EqualContents(_iterator, _endProperty);
        }
        private bool IsSingleLine(SerializedProperty property)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.Vector3:
                case SerializedPropertyType.Vector2:
                case SerializedPropertyType.Vector3Int:
                case SerializedPropertyType.Vector2Int:
                case SerializedPropertyType.Vector4:
                case SerializedPropertyType.Quaternion:
                case SerializedPropertyType.Rect:
                case SerializedPropertyType.RectInt:
                case SerializedPropertyType.Bounds:
                case SerializedPropertyType.BoundsInt:
                    return true;
            }

            return false;
        }
        private bool NextVisible()
        {
            return _iterator.NextVisible(true);
        }
    }
}
