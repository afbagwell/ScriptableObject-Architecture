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
        // In the editor an asset stays in memory between play sessions, so without this a value
        // changed while playing would still be there the next time Play is pressed, while a build
        // starts from the saved value. Subclasses that hold runtime state call
        // StartPlayModeRestore() from OnEnable and StopPlayModeRestore() from OnDisable: the asset's
        // serialized state is saved when play starts and put back when play stops.
        //
        // The snapshot lives in SessionState, not in a field, because entering play mode reloads
        // scripts and that reload does not keep an asset's non-serialized fields.

        private string PlayModeSnapshotKey { get { return "SOArchitecture.PlayModeSnapshot." + GetInstanceID(); } }

        protected void StartPlayModeRestore()
        {
            // Loaded during play (no game code has changed it yet): this is the edit-mode state.
            // Always overwrite, so a snapshot left over from an earlier session is never used.
            if (Application.isPlaying)
                SavePlayModeSnapshot();

            // Subscribe even if not yet an asset: the Create menu calls CreateInstance (which runs
            // OnEnable) before the asset is saved. Persistence is checked when play starts.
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
                SessionState.SetString(PlayModeSnapshotKey, EditorJsonUtility.ToJson(this));
        }
#endif
    }
}
