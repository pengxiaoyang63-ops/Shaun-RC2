using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public StoryUILogOut storyUILogOut;
    public bool FollowPlayer;
    public Transform Playertransform;
    public float CamX;
    public float CamY;
    public float PlayerX;
    public float PlayerY;
    public float CamIndex;
    public bool fixY;
    public bool fixX;
    // Start is called before the first frame update
    void Start()
    {
        GameObject Obj = GameObject.FindGameObjectWithTag("Player");
        if (Obj != null)
            Playertransform = Obj.transform;
        else
            Debug.LogWarning($"{name}：未找到 Tag 为 Player 的对象，镜头无法跟随。", this);

        Obj = GameObject.Find("StoryUILogOuter");
        if (Obj != null)
            storyUILogOut = Obj.GetComponent<StoryUILogOut>();

        FollowPlayer = true;
        CamIndex = 0;
        fixX = false;
        fixY = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Playertransform == null) return;

        UpdatePosition();
        StoryPlayCheck();
        SetPostion();
    }

    private void OnEnable()
    {
        SaveManager.OnSaveDataLoaded += SnapToPlayer;
    }

    private void OnDisable()
    {
        SaveManager.OnSaveDataLoaded -= SnapToPlayer;
    }

    // 读档把玩家瞬移走之后，镜头立刻跟过去，避免镜头停在原地或飞到场景中间
    private void SnapToPlayer()
    {
        if (Playertransform == null) return;

        PlayerX = Playertransform.position.x;
        PlayerY = Playertransform.position.y;
        CamIndex = 0;
        FollowPlayer = true;
        SetPostion();
    }
    void StoryPlayCheck()
    {
        if (storyUILogOut == null || !storyUILogOut.StoryPlay)
            {
                CamIndex = 0;
                FollowPlayer = true;
            }
            else
            {
                FollowPlayer = false;
                CamIndex = 0.5f;
            }
    }
    void SetPostion()
    {
        if (!fixX)
        {
            transform.position = new Vector2(PlayerX+(CamX-PlayerX)*CamIndex,transform.position.y);
        }
        if (!fixY)
        {
            transform.position = new Vector2(transform.position.x,PlayerY+(CamY-PlayerY)*CamIndex);
        }
    }
    void UpdatePosition()
    {
        PlayerX = Playertransform.position.x;
        PlayerY = Playertransform.position.y;
        if (FollowPlayer)
        {
            CamX = transform.position.x;
            CamY = transform.position.y;
        }
    }
}
