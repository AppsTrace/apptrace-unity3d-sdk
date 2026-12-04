using cn.apptrace.unity;
using UnityEngine;

public sealed class ApptraceExampleUI : MonoBehaviour
{
    private Apptrace apptrace;
    private string result = "Waiting for install or wake-up parameters.";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        new GameObject("Apptrace Example UI").AddComponent<ApptraceExampleUI>();
    }

    private void Start()
    {
        apptrace = FindObjectOfType<Apptrace>();
        if (apptrace == null)
        {
            result = "The scene is missing the Apptrace prefab.";
            return;
        }

#if UNITY_EDITOR
        result = "Build and run on Android or iOS to test native callbacks.";
#else
        apptrace.RegisterWakeUp(data => ShowResult("Wake-up", data));
#endif
    }

    private void OnGUI()
    {
        var scale = Mathf.Max(0.75f, Mathf.Min(Screen.width / 500f, Screen.height / 320f));
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        GUI.Box(new Rect(16, 16, 440, 250), "Apptrace Unity Example");
        GUI.enabled = apptrace != null && !Application.isEditor;
        if (GUI.Button(new Rect(30, 54, 225, 42), "Get install parameters"))
        {
            result = "Requesting install parameters...";
            apptrace.GetInstall(data => ShowResult("Install", data));
        }

        GUI.enabled = true;
        GUI.TextArea(new Rect(30, 110, 410, 136), result);
    }

    private void ShowResult(string source, ApptraceAppData data)
    {
        if (data == null)
        {
            result = source + ": No callback data.";
            return;
        }

        result = $"{source}\nCode: {data.code}\nMessage: {data.msg}\nParameters: {data.paramsData}";
    }
}
