using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Strikora.Performance
{
    public sealed class SceneLoadHelper : MonoBehaviour
    {
        public void LoadSceneAsync(string sceneName)
        {
            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation == null) yield break;
            operation.allowSceneActivation = false;
            while (operation.progress < 0.9f) yield return null;
            operation.allowSceneActivation = true;
        }
    }
}