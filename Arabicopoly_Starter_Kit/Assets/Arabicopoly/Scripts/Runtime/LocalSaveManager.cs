using System.IO;
using UnityEngine;

namespace Arabicopoly
{
    public static class LocalSaveManager
    {
        private static string SavePath =>
            Path.Combine(Application.persistentDataPath, "arabicopoly_save.json");

        public static void Save(LocalSaveData data)
        {
            try
            {
                string json = JsonUtility.ToJson(data, true);
                string tempPath = SavePath + ".tmp";
                File.WriteAllText(tempPath, json);

                if (File.Exists(SavePath))
                    File.Delete(SavePath);

                File.Move(tempPath, SavePath);
                Debug.Log("Progress disimpan: " + SavePath);
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Gagal menyimpan progress: " + ex.Message);
            }
        }

        public static LocalSaveData Load()
        {
            if (!File.Exists(SavePath)) return null;

            try
            {
                return JsonUtility.FromJson<LocalSaveData>(File.ReadAllText(SavePath));
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Gagal membaca save: " + ex.Message);
                return null;
            }
        }
    }
}
