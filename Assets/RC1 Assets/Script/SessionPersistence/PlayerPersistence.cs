using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPersistence : MonoBehaviour, IDataPersistence
{

    public SaveManager saveManager;

    // 场景里摆好的出生点：用来识别“读档后又被重置回原点”的不可信状态
    private Vector2 spawnPosition;
    private Vector2 loadedPosition;
    private bool hasLoadedPosition;

    private string SceneName => gameObject.scene.name;

    //Register objects
    void Awake()
    {
        spawnPosition = transform.position;

        if (saveManager != null)
            saveManager.Register(this);
        else
            Debug.LogError($"{name}：没有指定 SaveManager，读档 / 存档会被跳过。", this);
    }
    public void SaveData(SaveData savedata)
    {
        Vector2 current = transform.position;

        if (!IsFinite(current))
        {
            Debug.LogWarning($"{name}：玩家位置无效，跳过本次存档。", this);
            return;
        }

        // 读档后玩家位置又被重置回出生点（场景重载、对象重建等），
        // 这一刻的位置不可信，不要用它覆盖已经记录好的位置
        if (hasLoadedPosition
            && (loadedPosition - spawnPosition).sqrMagnitude > 0.01f
            && (current - spawnPosition).sqrMagnitude <= 0.01f)
        {
            Debug.LogWarning($"{name}：玩家停在出生点而存档位置在别处，已跳过本次存档以免覆盖。", this);
            return;
        }

        savedata.SetPlayerPosition(SceneName, current);
    }

    public void LoadData(SaveData savedata)
    {
        if (!savedata.TryGetPlayerPosition(SceneName, out Vector2 position))
            return;

        if (!IsFinite(position))
        {
            Debug.LogWarning($"{name}：存档里的位置无效，跳过读档。", this);
            return;
        }

        transform.position = position;
        loadedPosition = position;
        hasLoadedPosition = true;
    }

    private static bool IsFinite(Vector2 value)
    {
        return !float.IsNaN(value.x) && !float.IsInfinity(value.x)
            && !float.IsNaN(value.y) && !float.IsInfinity(value.y);
    }

}
