using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    public abstract class BaseVariable : GameEventBase
    {
        public abstract bool IsClamped { get; }
        public abstract bool Clampable { get; }
        public abstract bool ReadOnly { get; }
        public abstract System.Type Type { get; }
        public abstract System.Type ReferenceType { get; }
        public abstract object BaseValue { get; set; }
        public abstract bool UseDefaultValue { get; }
    }
    public abstract class BaseVariable<T> : BaseVariable
    {
        public virtual T Value
        {
            get
            {
                return _value;
            }
            set
            {
                _value = SetValue(value);
            }
        }

        public T DefaultValue
        {
            get => _defaultValue;
            set => _defaultValue = value;
        }

        public virtual T MinClampValue
        {
            get
            {
                if(Clampable)
                {
                    return _minClampedValue;
                }
                else
                {
                    return default(T);
                }
            }
        }

        public virtual T MaxClampValue
        {
            get
            {
                if(Clampable)
                {
                    return _maxClampedValue;
                }
                else
                {
                    return default(T);
                }
            }
        }

        public override bool Clampable { get { return false; } }
        public override bool ReadOnly { get { return _readOnly; } }
        public override bool IsClamped { get { return _isClamped; } }
        public override System.Type Type { get { return typeof(T); } }
        public override System.Type ReferenceType => typeof(BaseReference<T, BaseVariable<T>>);
        public override bool UseDefaultValue => _useDefaultValue;

        public override object BaseValue
        {
            get
            {
                return _value;
            }
            set
            {
                SetValue((T)value);
            }
        }

        [SerializeField]
        protected T _value = default(T);
        [SerializeField]
        private bool _readOnly = false;
        [SerializeField]
        private bool _useDefaultValue = false;
        [SerializeField]
        private bool _raiseWarning = true;
        [SerializeField]
        protected bool _isClamped = false;
        [SerializeField]
        protected T _minClampedValue = default(T);
        [SerializeField]
        protected T _maxClampedValue = default(T);
        [SerializeField]
        protected T _defaultValue;
        
        private T _oldValue;

        public virtual T SetValue(BaseVariable<T> value)
        {
            return SetValue(value.Value);
        }
        public virtual T SetValue(T newValue)
        {
            if (ReadOnly)
            {
                RaiseReadonlyWarning();
                return _value;
            }

            return ApplyValue(newValue);
        }
        // Read-only stops writes from game code, not the variable's own upkeep
        // (inspector validation, resetting to the default value).
        private T ApplyValue(T newValue)
        {
            if(Clampable && IsClamped)
            {
                newValue = ClampValue(newValue);
            }

            _value = newValue;

            if (!AreValuesEqual(newValue, _oldValue))
                Raise();

            _oldValue = _value;

            return newValue;
        }
        protected virtual bool AreValuesEqual(T a, T b)
        {
            if (a != null) return a.Equals(b);

            return b == null;
        }
        protected virtual T ClampValue(T value)
        {
            return value;
        }
        private void RaiseReadonlyWarning()
        {
            if (!ReadOnly || !_raiseWarning)
                return;

            Debug.LogWarning("Tried to set value on " + name + ", but value is readonly!", this);
        }
        public override string ToString()
        {
            return _value == null ? "null" : _value.ToString();
        }
        public static implicit operator T(BaseVariable<T> variable)
        {
            return variable.Value;
        }
        // Unity messages are virtual so a subclass overrides them (and calls base) instead of
        // hiding them, which would silently skip the default-value reset and play-mode restore.
        public virtual void OnValidate()
        {
            ApplyValue(_value);
        }
        public virtual void OnEnable()
        {
            _oldValue = _value;

            if(UseDefaultValue)
                ResetToDefaultValue();

#if UNITY_EDITOR
            StartPlayModeRestore();
#endif
        }
        protected virtual void OnDisable()
        {
#if UNITY_EDITOR
            StopPlayModeRestore();
#endif
        }

#if UNITY_EDITOR
        protected override void OnPlayModeStateRestored()
        {
            _oldValue = _value;
        }
#endif

        private void ResetToDefaultValue()
        {
            ApplyValue(_defaultValue);
        }
    }
    public abstract class BaseVariable<T, TEvent> : BaseVariable<T> where TEvent : UnityEvent<T>, new()
    {
        // Created here because Unity only fills serialized fields when it loads an object, so a
        // variable made with CreateInstance would otherwise have a null event.
        [SerializeField]
        private TEvent _event = new TEvent();

        public override void Raise()
        {
            base.Raise();

            _event.Invoke(Value);
        }
        public void AddListener(UnityAction<T> callback)
        {
            _event.AddListener(callback);
        }
        public void RemoveListener(UnityAction<T> callback)
        {
            _event.RemoveListener(callback);
        }
        public override void RemoveAll()
        {
            base.RemoveAll();
            _event.RemoveAllListeners();
        }
    }
}