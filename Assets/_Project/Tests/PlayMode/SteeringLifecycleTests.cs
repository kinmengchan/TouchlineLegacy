using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Touchline.Presentation;

public class SteeringLifecycleTests
{
    [UnityTest]
    public IEnumerator InterruptionsCancelHeldSprint()
    {
        yield return SceneManager.LoadSceneAsync("Match2D");
        yield return null;
        var host = Object.FindAnyObjectByType<FoundationScreen>();
        var root = host.GetComponent<UIDocument>().rootVisualElement;
        var sprint = root.Q("Sprint");
        foreach (string cause in new[] {"OnApplicationFocus","OnApplicationPause","Pause"})
        {
            using (var down = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, button = 0 }))
            {
                down.target = sprint;
                sprint.SendEvent(down);
            }
            Assert.IsTrue(sprint.ClassListContains("held"),cause);
            if (cause == "Pause") Submit("Pause");
            else host.SendMessage(cause,cause == "OnApplicationPause");
            Assert.IsFalse(sprint.ClassListContains("held"));
            Assert.AreEqual(DisplayStyle.Flex,root.Q("Paused").style.display.value);
            Submit("Resume");
            yield return null;
            Assert.IsFalse(sprint.ClassListContains("held"));
            Assert.AreEqual(DisplayStyle.None,root.Q("Paused").style.display.value);
        }

        void Submit(string name)
        {
            using var submit = NavigationSubmitEvent.GetPooled();
            var button = root.Q<Button>(name);
            submit.target = button;
            button.SendEvent(submit);
        }
    }
}
