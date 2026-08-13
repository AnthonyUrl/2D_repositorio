using UnityEngine;
using System.IO;
using System;

public class SaveSystem : MonoBehaviour
{
    private const string SaveFileName = "GameData.json";

    public static void SaveGame(GameData data)
    {
        data.lastSaveDate = DateTime.UtcNow.ToLocalTime().ToString("o");
        string json = JsonUtility.ToJson(data, true);
        string path = GetSaveFilePath();
        File.WriteAllText(path, json);
    }

    public static GameData LoadGame()
    {
        string path = GetSaveFilePath();
        if(File.Exists(path))
        {
            string json = File.ReadAllText(path);
            GameData data = JsonUtility.FromJson<GameData>(json);
            print($"Datos cargados correctamente. Ultimo acceso {data.lastSaveDate}");
            return data;
        }
        else
        {
            Debug.LogWarning("No se encontró el archivo de guardado. Creando uno nuevo...");
            return new GameData();
        }
    }

    public static bool DeleteSaveFile()
    {
        string path = GetSaveFilePath();
        if(File.Exists(path))
        {
            try
            {
                File.Delete(path);
                Debug.Log($"Archivo de guardado eliminado correctamente: {path}");
                return true;
            }
            catch(Exception e)
            {
                Debug.LogError($"No se pudo eliminar el archivo de guardado: {e.Message}");
                return false;
            }
        }

        Debug.LogWarning("No existe archivo de guardado para eliminar.");
        return false;
    }

    private static string GetSaveFilePath()
    {
        return Path.Combine(Application.persistentDataPath, SaveFileName);
    }

}
