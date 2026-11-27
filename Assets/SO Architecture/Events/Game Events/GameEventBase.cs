using UnityEngine;
using System.Collections.Generic;

namespace ScriptableObjectArchitecture
{
    public abstract class GameEventBase<T> : GameEventBase, IGameEvent<T>, IStackTraceObject
    {
        private readonly List<IGameEventListener<T>> _typedListeners = new List<IGameEventListener<T>>();
        private readonly List<System.Action<T>> _typedActions = new List<System.Action<T>>();

        [SerializeField]
        protected T _debugValue = default(T);

        public void Raise(T value)
        {
            AddStackTrace(value);

            InvokeAll(_typedListeners, value, (listener, v) => listener.OnEventRaised(v));
            InvokeAll(_listeners, listener => listener.OnEventRaised());
            InvokeAll(_typedActions, value, (action, v) => action(v));
            InvokeAll(_actions, action => action());
        }
        public void AddListener(IGameEventListener<T> listener)
        {
            if (!_typedListeners.Contains(listener))
                _typedListeners.Add(listener);
        }
        public void RemoveListener(IGameEventListener<T> listener)
        {
            _typedListeners.Remove(listener);
        }
        public void AddListener(System.Action<T> action)
        {
            if (!_typedActions.Contains(action))
                _typedActions.Add(action);
        }
        public void RemoveListener(System.Action<T> action)
        {
            _typedActions.Remove(action);
        }
        public override string ToString()
        {
            return "GameEventBase<" + typeof(T) + ">";
        }
    }
    public abstract class GameEventBase : SOArchitectureBaseObject, IGameEvent, IStackTraceObject
    {
        protected readonly List<IGameEventListener> _listeners = new List<IGameEventListener>();
        protected readonly List<System.Action> _actions = new List<System.Action>();

        public List<StackTraceEntry> StackTraces { get { return _stackTraces; } }
        private List<StackTraceEntry> _stackTraces = new List<StackTraceEntry>();

        public void AddStackTrace()
        {
#if UNITY_EDITOR
            if (SOArchitecturePreferences.IsDebugEnabled)
                StackTraceEntry.AddTo(_stackTraces, StackTraceEntry.Create());
#endif
        }
        public void AddStackTrace(object value)
        {
#if UNITY_EDITOR
            if(SOArchitecturePreferences.IsDebugEnabled)
                StackTraceEntry.AddTo(_stackTraces, StackTraceEntry.Create(value));
#endif
        }

        public virtual void Raise()
        {
            AddStackTrace();

            InvokeAll(_listeners, listener => listener.OnEventRaised());
            InvokeAll(_actions, action => action());
        }

        /// <summary>
        /// Calls every item, newest first, from a snapshot of the list. A callback may add or remove
        /// listeners (e.g. by disabling their GameObject): each item is called at most once, items
        /// removed during the raise are skipped, and items added during it wait for the next raise.
        /// The snapshot comes from a pool, so a raise allocates nothing. Pass non-capturing lambdas.
        /// </summary>
        protected static void InvokeAll<TItem, TArg>(List<TItem> list, TArg arg, System.Action<TItem, TArg> invoke)
        {
            if (list.Count == 0)
                return;

            List<TItem> snapshot = UnityEngine.Pool.ListPool<TItem>.Get();
            try
            {
                snapshot.AddRange(list);

                for (int i = snapshot.Count - 1; i >= 0; i--)
                {
                    if (list.Contains(snapshot[i]))
                        invoke(snapshot[i], arg);
                }
            }
            finally
            {
                UnityEngine.Pool.ListPool<TItem>.Release(snapshot);
            }
        }
        protected static void InvokeAll<TItem>(List<TItem> list, System.Action<TItem> invoke)
        {
            InvokeAll(list, invoke, (item, call) => call(item));
        }
        public void AddListener(IGameEventListener listener)
        {
            if (!_listeners.Contains(listener))
                _listeners.Add(listener);
        }
        public void RemoveListener(IGameEventListener listener)
        {
            _listeners.Remove(listener);
        }
        public void AddListener(System.Action action)
        {
            if (!_actions.Contains(action))
                _actions.Add(action);
        }
        public void RemoveListener(System.Action action)
        {
            _actions.Remove(action);
        }
        public virtual void RemoveAll()
        {
            _listeners.RemoveRange(0, _listeners.Count);
            _actions.RemoveRange(0, _actions.Count);
        }
    } 
}