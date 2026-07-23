using UnityEngine;
using Petronas.Kiosk.Audio;
using DG.Tweening;
using System;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Petronas.Kiosk.Scenes
{
    public class Scr_SceneManager : MonoBehaviour
    {
        public static Scr_SceneManager Instance;
        public static Action<int> OnSceneChanged;

        [SerializeField] private Scr_SceneController[] sceneControllers;
        [SerializeField] private int newSceneIndex;

        private int currSceneIndex = -1;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(this);
        }

        private void Start()
        {
            foreach (Scr_SceneController controller in sceneControllers)
            {
                controller.OnSceneEnd();
            }
        }

        public void ChangeScene(int newSceneIndex)
        {
            if (newSceneIndex < 0 && newSceneIndex >= sceneControllers.Length || newSceneIndex == currSceneIndex)
                return;

            Scr_NarrationManager.Instance.StopNarration();
            DOTween.KillAll();
            Scr_HandCoachManager.Instance.DisableHandCoach();

            if (currSceneIndex >= 0 && currSceneIndex < sceneControllers.Length)
                sceneControllers[currSceneIndex].OnSceneEnd();

            currSceneIndex = newSceneIndex;
            sceneControllers[currSceneIndex].OnSceneStart();

            OnSceneChanged?.Invoke(newSceneIndex);
        }

        public void ChangeNewScene()
        {
            ChangeScene(newSceneIndex);
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(Scr_SceneManager))]
    public class Scr_SceneManagerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var myScript = target as Scr_SceneManager;
            if (GUILayout.Button("ChangeScene"))
                myScript.ChangeNewScene();
         }
    }
#endif
}