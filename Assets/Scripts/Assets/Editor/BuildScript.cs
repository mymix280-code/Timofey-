using UnityEditor;

public static class BuildScript
{
    public static void BuildApk()
    {
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Classroom.unity" },
            locationPathName = "Builds/Android/timofey_3d.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        BuildPipeline.BuildPlayer(opts);
    }
}
