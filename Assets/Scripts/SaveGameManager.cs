
using UnityEngine;
/// <summary>
/// Holds the player data of score and turns and cards so far played by player.
/// </summary>
public class SaveGameManager
{
    private const string SAVE_KEY = "MEMORY_GAME_SAVE";

    public static void Save(SaveGameData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    public static SaveGameData Load()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
            return null;

        try
        {
            string json = PlayerPrefs.GetString(SAVE_KEY);
            return JsonUtility.FromJson<SaveGameData>(json);
        }
        catch
        {
            Debug.LogWarning("Save data corrupted. Resetting save.");
            PlayerPrefs.DeleteKey(SAVE_KEY);
            return null;
        }
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(SAVE_KEY);
    }
}
