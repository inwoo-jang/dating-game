using System.IO;
using DatingSim.Core;
using UnityEngine;

namespace DatingSim.Save
{
    /// <summary>JsonUtility 한 장짜리 세이브. WebGL에서는 PlayerPrefs로 자동 전환된다.</summary>
    public static class SaveManager
    {
        const string PrefsKey = "datingsim_save";
        static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

        public static void Save(GameState state)
        {
            string json = JsonUtility.ToJson(state);
#if UNITY_WEBGL && !UNITY_EDITOR
            PlayerPrefs.SetString(PrefsKey, json);
            PlayerPrefs.Save();
#else
            File.WriteAllText(FilePath, json);
#endif
        }

        public static GameState Load()
        {
            string json = null;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (PlayerPrefs.HasKey(PrefsKey)) json = PlayerPrefs.GetString(PrefsKey);
#else
            if (File.Exists(FilePath)) json = File.ReadAllText(FilePath);
#endif
            if (string.IsNullOrEmpty(json)) return null;
            return JsonUtility.FromJson<GameState>(json);
        }

        public static bool HasSave()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PlayerPrefs.HasKey(PrefsKey);
#else
            return File.Exists(FilePath);
#endif
        }

        public static void Delete()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            PlayerPrefs.DeleteKey(PrefsKey);
#else
            if (File.Exists(FilePath)) File.Delete(FilePath);
#endif
        }
    }
}
