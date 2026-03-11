using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private string savePath;

    private void Awake()
    {
        savePath = Application.persistentDataPath + "/player_save.json";
    }

    public void SaveGame(Vector3 playerPos)
    {
        PlayerSaveData data = new PlayerSaveData();
        data.position[0] = playerPos.x;
        data.position[1] = playerPos.y;
        data.position[2] = playerPos.z;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);
        Debug.Log("Game saved too" + savePath);
    }

    public Vector3 LoadGame()
    {
        if(File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);
            Vector3 playerData = new Vector3(data.position[0], data.position[1], data.position[2]);
            return playerData;
        }

        Debug.LogWarning("no save file at " +  savePath);
        return Vector3.zero;
    }
}
