using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int highScore;
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    public int HighScore;

    private string savePath;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Application.persistentDataPath + "/savefile.json";
        LoadScore();
    }

    public void SaveScore()
    {
        SaveData data = new SaveData();
        data.highScore = HighScore;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(savePath, json);
    }

    public void LoadScore()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            HighScore = data.highScore;
        }
        else
        {
            HighScore = 0;
        }
    }
}
