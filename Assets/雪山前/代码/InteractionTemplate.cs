using UnityEngine;

/// <summary>
/// 最简交互：靠近目标后按 F，切换它的显示和碰撞。
/// </summary>
public class InteractionTemplate : MonoBehaviour
{
    [Tooltip("交互者（通常是主角）。留空时自动查找 Tag 为 Player 的对象")]
    public Transform interactor;

    [Tooltip("交互者进入该距离内才能触发")]
    public float detectDistance = 6f;

    [Tooltip("触发交互的按键")]
    public KeyCode triggerKey = KeyCode.F;

    [Header("显示")]
    [Tooltip("要切换显示的目标。留空时切换自己")]
    public Transform target;

    [Header("碰撞")]
    [Tooltip("是否和显示一起切换碰撞体")]
    public bool toggleColliders = true;

    [Tooltip("碰撞体所在的目标。留空时跟随显示目标")]
    public Transform colliderTarget;

    /// <summary>当前是否显示。</summary>
    public bool IsVisible { get; private set; } = true;

    private SpriteRenderer[] renderers;
    private Collider2D[] colliders;
    private bool[] colliderEnabledStates;

    private void Awake()
    {
        Transform visibleRoot = target != null ? target : transform;
        renderers = visibleRoot.GetComponentsInChildren<SpriteRenderer>(true);

        Transform colliderRoot = colliderTarget != null ? colliderTarget : visibleRoot;
        colliders = colliderRoot.GetComponentsInChildren<Collider2D>(true);

        // 记录原本的启用状态，重新显示时按原样恢复
        colliderEnabledStates = new bool[colliders.Length];
        for (int i = 0; i < colliders.Length; i++)
            colliderEnabledStates[i] = colliders[i].enabled;
    }

    private void Start()
    {
        if (interactor == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                interactor = player.transform;
            else
                Debug.LogWarning($"{name}：未找到 Tag 为 Player 的对象，请手动指定 interactor。", this);
        }
    }

    private void Update()
    {
        if (interactor == null) return;

        // 用平方距离比较，避免开平方
        Vector3 offset = interactor.position - transform.position;
        if (offset.sqrMagnitude > detectDistance * detectDistance) return;

        if (Input.GetKeyDown(triggerKey))
        {
            SetVisible(!IsVisible);
        }
    }
    private void SetVisible(bool visible)
    {
        IsVisible = visible;

        foreach (SpriteRenderer item in renderers)
            item.enabled = visible;

        if (!toggleColliders) return;

        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = visible && colliderEnabledStates[i];
    }
}