using System;
using UnityEngine;

namespace ScriptableObjectArchitecture
{
    public class StackTraceEntry : IEquatable<StackTraceEntry>
    {
        private StackTraceEntry(string trace)
        {
            _id = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            _stackTrace = trace;

            if (Application.isPlaying)
            {
                _frameCount = Time.frameCount;
            }
        }
        private StackTraceEntry(string trace, object value)
        {
            _value = value;
            _constructedWithValue = true;
            _id = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            _stackTrace = trace;

            if (Application.isPlaying)
            {
                _frameCount = Time.frameCount;
            }
        }

        private readonly int _id;
        private readonly int _frameCount;
        private readonly string _stackTrace;
        private readonly object _value;
        private readonly bool _constructedWithValue = false;

        /// <summary>
        /// Most stack traces kept per event or listener. Older ones are dropped.
        /// </summary>
        public const int MAX_ENTRIES = 100;

        /// <summary>
        /// Inserts the newest entry first and drops the oldest once the list is over <see cref="MAX_ENTRIES"/>.
        /// </summary>
        public static void AddTo(System.Collections.Generic.List<StackTraceEntry> list, StackTraceEntry entry)
        {
            list.Insert(0, entry);

            if (list.Count > MAX_ENTRIES)
                list.RemoveAt(list.Count - 1);
        }
        public static StackTraceEntry Create(object obj)
        {
            return new StackTraceEntry(Environment.StackTrace, obj);
        }
        public static StackTraceEntry Create()
        {
            return new StackTraceEntry(Environment.StackTrace);
        }
        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            if (obj is StackTraceEntry)
            {
                return Equals(obj as StackTraceEntry);
            }

            return false;
        }
        public bool Equals(StackTraceEntry other)
        {
            return other._id == this._id;
        }
        public override int GetHashCode()
        {
            return _id;
        }
        public override string ToString()
        {
            if (_constructedWithValue)
            {
                return string.Format("{1}   [{0}] {2}", _value == null ? "null" : _value.ToString(), _frameCount, _stackTrace);
            }
            else
            {
                return string.Format("{0} {1}", _frameCount, _stackTrace);
            }
        }

        public static implicit operator string(StackTraceEntry trace)
        {
            return trace.ToString();
        }
    }
}