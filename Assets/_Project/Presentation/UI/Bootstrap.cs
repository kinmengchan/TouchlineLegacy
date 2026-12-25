using UnityEngine;
using UnityEngine.SceneManagement;

namespace Touchline.Presentation
{
    public sealed class Bootstrap : MonoBehaviour
    {
        void Start() => SceneManager.LoadSceneAsync("MainMenu");
    }
}
