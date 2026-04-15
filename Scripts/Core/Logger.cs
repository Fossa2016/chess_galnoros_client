namespace Core
{
    using System.Diagnostics;

    public static class Logg
    {
        [Conditional("UNITY_EDITOR")]
        public static void Log(object obj)
        {
            UnityEngine.Debug.Log(obj);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogWarning(object obj)
        {
            UnityEngine.Debug.LogWarning(obj);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogError(object obj)
        {
            UnityEngine.Debug.LogError(obj);
        }
    }
}