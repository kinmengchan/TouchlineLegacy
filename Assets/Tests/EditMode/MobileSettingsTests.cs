using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class MobileSettingsTests
{
    [Test]
    public void PrototypeUsesPortraitAndMobileMinimums()
    {
        Assert.That(PlayerSettings.defaultInterfaceOrientation, Is.EqualTo(UIOrientation.Portrait));
        Assert.That((int)PlayerSettings.Android.minSdkVersion, Is.EqualTo(29));
        Assert.That(PlayerSettings.iOS.targetOSVersionString, Is.EqualTo("16.0"));
        Assert.That(PlayerSettings.Android.targetArchitectures, Is.EqualTo(AndroidArchitecture.ARM64));
    }
}
