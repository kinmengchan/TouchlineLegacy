using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

public class MatchdayTests
{
    [UnityTest]
    public IEnumerator PanelsAndMotionSurviveMenuReload()
    {
        const string key = "Touchline.Menu.ReduceMotion";
        int saved = PlayerPrefs.GetInt(key, -1);
        VisualElement root = null;
        void Submit(string id)
        {
            var button = root.Q<Button>(id);
            Assert.That(button.parent.style.display.value, Is.EqualTo(DisplayStyle.Flex), id);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        try
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            root = Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            var lights = root.Q("StadiumLights");
            Assert.That(lights.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(lights.style.display.value, Is.EqualTo(saved == 1 ? DisplayStyle.None : DisplayStyle.Flex));
            Submit("SceneGallery");
            Assert.That(root.Q("Home").style.display.value, Is.EqualTo(DisplayStyle.None));
            Submit("CloseGallery");
            Submit("Settings");
            Submit("Motion");
            Assert.That(lights.style.display.value, Is.EqualTo(saved == 1 ? DisplayStyle.Flex : DisplayStyle.None));
            Assert.That(PlayerPrefs.GetInt(key), Is.EqualTo(saved == 1 ? 0 : 1));
            Submit("CloseSettings");
            yield return SceneManager.LoadSceneAsync("MainMenu");
            root = Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            Submit("Settings");
            Assert.That(root.Q("StadiumLights").style.display.value,
                Is.EqualTo(saved == 1 ? DisplayStyle.Flex : DisplayStyle.None));
            Assert.That(root.Q<Button>("Motion").Q<Label>().text,
                Does.EndWith(saved == 1 ? "ON" : "OFF"));
            Submit("CloseSettings");
            Assert.That(root.Q("Home").style.display.value, Is.EqualTo(DisplayStyle.Flex));
        }
        finally
        {
            if (saved == -1) PlayerPrefs.DeleteKey(key);
            else PlayerPrefs.SetInt(key, saved);
            PlayerPrefs.Save();
        }
    }
}
