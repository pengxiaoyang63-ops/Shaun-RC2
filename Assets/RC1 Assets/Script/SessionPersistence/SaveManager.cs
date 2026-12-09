using System;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Collections;

public class SaveManager : MonoBehaviour
{

    public static event Action OnSaveDataLoaded;
    
    private readonly List<IDataPersistence> dataPersistenceObjects = new();
    private string SavePath => Path.Combine(Application.dataPath, "..", "save.json");
    private string BackupPath => SavePath + ".bak";

    // 读档完成之前不允许写档，否则会把场景初始状态（原点）覆盖到存档里
    private bool hasLoaded;

    // Register objects that implement the IDataPersistence interface
    public void Register(IDataPersistence dataPersistence)
    {
        if (dataPersistence == null || dataPersistenceObjects.Contains(dataPersistence))
            return;

        dataPersistenceObjects.Add(dataPersistence);
    }

    void Start()
    {
        StartCoroutine(LoadAfterInit());
    }

    private void Update()
    {
        ManualSave();
        ManualLoad();
    }

    // Load after initialization
    private IEnumerator LoadAfterInit()
    {
        yield return null;
        LoadData();
    }

    // Save
    public void SaveData()
    {
        if (!hasLoaded)
        {
            Debug.LogWarning("存档还没读取完成，已跳过本次存档以免覆盖。");
            return;
        }

        SaveData saveData = new();

        foreach (var obj in dataPersistenceObjects)
            obj.SaveData(saveData);
        

        string json = JsonUtility.ToJson(saveData, true); //true makes it pretty printed
        WriteToDisk(json);
    }

    private void WriteToDisk(string json)
    {
        try
        {
            // 先写临时文件，再把旧档备份，最后替换，避免写到一半时存档损坏
            string tempPath = SavePath + ".tmp";
            File.WriteAllText(tempPath, json);

            if (File.Exists(SavePath))
                File.Copy(SavePath, BackupPath, true);

            File.Copy(tempPath, SavePath, true);
            File.Delete(tempPath);

            Debug.Log($"Saved data to {SavePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"保存失败：{e.Message}");
        }
    }

    // Load
    public void LoadData()
    {
        SaveData data = ReadFromDisk();
        bool hasSaveFile = File.Exists(SavePath) || File.Exists(BackupPath);

        // 没有存档时算作“新游戏”，可以正常写档；有存档但读不出来时保持锁定，避免写坏
        hasLoaded = data != null || !hasSaveFile;

        if (data == null)
        {
            Debug.Log($"Save file not found in {SavePath}");
            return;
        }

        foreach (var obj in dataPersistenceObjects)
            obj.LoadData(data);

        OnSaveDataLoaded?.Invoke();

        Debug.Log($"Loaded data from {SavePath}");
    }

    private SaveData ReadFromDisk()
    {
        SaveData data = TryRead(SavePath);
        if (data == null)
            data = TryRead(BackupPath);

        return data;
    }

    private SaveData TryRead(string path)
    {
        if (!File.Exists(path)) return null;

        try
        {
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"读取存档 {path} 失败：{e.Message}");
            return null;
        }
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }

    private void ManualSave()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            SaveData();

            Debug.Log("Manually Saved");
        }
    }

    private void ManualLoad()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            LoadData();

            Debug.Log("Manually Loaded");
        }
    }
}
