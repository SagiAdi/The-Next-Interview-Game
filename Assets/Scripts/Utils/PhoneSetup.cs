using UnityEngine;

// Settings of the Android version. Runs once, before the first scene.
public static class PhoneSetup
{
    private const int FramesPerSecond = 60;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Apply()
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            return;
        }

        // The default on phones is 30, and the walking looks jumpy.
        Application.targetFrameRate = FramesPerSecond;

        // Reading a puzzle takes time without touching the screen, so the phone must not turn it off.
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
}
