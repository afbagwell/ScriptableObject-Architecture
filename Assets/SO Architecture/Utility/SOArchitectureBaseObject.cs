using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ScriptableObjectArchitecture
{
    /// <summary>
    /// Base class for SOArchitecture assets
    /// </summary>
    public abstract class SOArchitectureBaseObject : ScriptableObject
    {
#if UNITY_EDITOR
        // In the Editor an asset stays in memory between Play sessions. Without a restore, a value changed in Play mode is still there at the next Play, but a build starts from the saved value.
        // Subclasses that hold runtime state call StartPlayModeRestore() from OnEnable and StopPlayModeRestore() from OnDisable. The serialized state is saved when Play starts and restored when Play stops.
        // The snapshot is in SessionState, not in a field, because the script reload on entering Play mode clears non-serialized fields.

        private string PlayModeSnapshotKey => "SOArchitecture.PlayModeSnapshot." + GetInstanceID();

        protected void StartPlayModeRestore()
        {
            // Loaded during play (no game code has changed it yet): this is the edit-mode state.
            // Always overwrite, so a snapshot left over from an earlier session is never used.
            if (Application.isPlaying)
            {
                SavePlayModeSnapshot();
            }

            // Subscribe even if this is not an asset yet: the Create menu calls CreateInstance (which runs OnEnable) before it saves the asset. Persistence is checked when Play starts.
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }
        protected void StopPlayModeRestore()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }
        /// <summary>
        /// Called after the edit-mode state has been put back, to resync non-serialized fields.
        /// </summary>
        protected virtual void OnPlayModeStateRestored() { }

        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            // The asset was destroyed (e.g. deleted) without OnDisable running: drop it.
            if (this == null)
            {
                SessionState.EraseString(PlayModeSnapshotKey);
                StopPlayModeRestore();
                return;
            }

            if (state == PlayModeStateChange.ExitingEditMode)
            {
                SavePlayModeSnapshot();
            }
            else if (state == PlayModeStateChange.EnteredEditMode)
            {
                string json = SessionState.GetString(PlayModeSnapshotKey, null);
                SessionState.EraseString(PlayModeSnapshotKey);

                if (!string.IsNullOrEmpty(json))
                {
                    EditorJsonUtility.FromJsonOverwrite(json, this);
                    OnPlayModeStateRestored();
                }
            }
        }
        private void SavePlayModeSnapshot()
        {
            // Only assets saved on disk outlive play mode; objects made at runtime are left alone.
            if (EditorUtility.IsPersistent(this))
            {
                SessionState.SetString(PlayModeSnapshotKey, EditorJsonUtility.ToJson(this));
            }
        }
#endif
    }
}
