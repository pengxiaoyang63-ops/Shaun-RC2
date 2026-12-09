using System.Collections.Generic;
using UnityEngine;

//Data that needs to be saved in Json
[System.Serializable]
public class SaveData
{
    // 旧版只有一个全局位置，保留下来用于兼容旧存档
    public Vector2 playerPosition;
    public List<ScenePlayerPosition> playerPositions = new List<ScenePlayerPosition>();
    public List<ItemStack> items = new List<ItemStack>();

    /// <summary>取某个场景记录的位置。旧存档没有分场景记录时，退回旧版的单一位置。</summary>
    public bool TryGetPlayerPosition(string sceneName, out Vector2 position)
    {
        position = Vector2.zero;

        if (playerPositions != null)
        {
            foreach (ScenePlayerPosition entry in playerPositions)
            {
                if (entry != null && entry.sceneName == sceneName)
                {
                    position = entry.position;
                    return true;
                }
            }
        }

        // 兼容旧存档：旧版只存了一个位置
        if (playerPosition != Vector2.zero)
        {
            position = playerPosition;
            return true;
        }

        return false;
    }

    /// <summary>写入某个场景的位置，已存在则覆盖。</summary>
    public void SetPlayerPosition(string sceneName, Vector2 position)
    {
        if (playerPositions == null)
            playerPositions = new List<ScenePlayerPosition>();

        foreach (ScenePlayerPosition entry in playerPositions)
        {
            if (entry != null && entry.sceneName == sceneName)
            {
                entry.position = position;
                return;
            }
        }

        playerPositions.Add(new ScenePlayerPosition { sceneName = sceneName, position = position });
    }
}

[System.Serializable]
public class ScenePlayerPosition
{
    public string sceneName;
    public Vector2 position;
}

[System.Serializable]
public class ItemStack
{
    public string itemId;
    public int count;
}
