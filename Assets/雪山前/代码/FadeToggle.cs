using System.Collections;
using UnityEngine;

/// <summary>
/// 渐变出现 / 渐变消失的表现脚本。
///
/// 用法与 Spin360 一致：挂在物体上，在 Inspector 里调参数，
/// 由 InteractionTemplate 的 onInteract 调用 Toggle()。
/// 只负责“表现”，不含任何检测或按键逻辑。
///
/// 逻辑：当前可见 → 淡出消失；当前不可见 → 淡入出现。
/// 淡入和淡出各自有独立的时长，可以分别控制。
/// </summary>
public class FadeToggle : MonoBehaviour
{
    [Tooltip("消失（淡出）所需时间，秒")]
    public float fadeOutDuration = 0.5f;

    [Tooltip("出现（淡入）所需时间，秒")]
    public float fadeInDuration = 0.5f;

    [Tooltip("完全消失后是否关闭碰撞体（门这类需要让玩家通过的物体建议勾选）")]
    public bool disableColliderWhenHidden = true;

    /// <summary>当前是否处于“出现”状态（淡入中视为已经出现）。</summary>
    public bool IsVisible { get; private set; } = true;

    private SpriteRenderer[] renderers;
    private Collider2D[] colliders;
    private float[] baseAlphas;
    private float currentAlpha = 1f;
    private Coroutine routine;

    private void Awake()
    {
        // 子物体也一起处理，方便把贴图放在子节点上
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        colliders = GetComponentsInChildren<Collider2D>(true);

        // 记录每个渲染器原本的 alpha，淡入时乘上去，避免把半透明的图弄坏
        baseAlphas = new float[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            baseAlphas[i] = renderers[i].color.a;

        IsVisible = true;
        SetAlpha(1f);
        SetCollidersEnabled(true);
    }

    /// <summary>
    /// 切换：可见就淡出，不可见就淡入。
    /// 在 Inspector 的 onInteract 里选这个方法。
    /// </summary>
    public void Toggle()
    {
        if (IsVisible) FadeOut();
        else FadeIn();
    }

    /// <summary>渐变消失。可在 Inspector 里单独挂接。</summary>
    public void FadeOut()
    {
        IsVisible = false;
        StartFade(0f, fadeOutDuration);
    }

    /// <summary>渐变出现。可在 Inspector 里单独挂接。</summary>
    public void FadeIn()
    {
        IsVisible = true;
        StartFade(1f, fadeInDuration);
    }

    private void StartFade(float target, float duration)
    {
        // 中途再按一次时，从当前 alpha 继续，不会跳变
        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(FadeRoutine(target, duration));
    }

    private IEnumerator FadeRoutine(float target, float duration)
    {
        float start = GetAlpha();

        // 开始出现时立刻恢复碰撞，避免淡入到一半还穿不过去
        if (target > 0f)
            SetCollidersEnabled(true);

        float totalTime = Mathf.Max(0.01f, duration);
        float elapsed = 0f;

        while (elapsed < totalTime)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / totalTime);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);   // 缓出，和 Spin360 的手感一致
            SetAlpha(Mathf.Lerp(start, target, eased));
            yield return null;
        }

        SetAlpha(target);

        // 完全消失后才关闭碰撞，淡出过程中仍然挡人
        if (target <= 0f && disableColliderWhenHidden)
            SetCollidersEnabled(false);

        routine = null;
    }

    private float GetAlpha()
    {
        return currentAlpha;
    }

    private void SetAlpha(float alpha)
    {
        currentAlpha = Mathf.Clamp01(alpha);
        if (renderers == null) return;

        for (int i = 0; i < renderers.Length; i++)
        {
            Color color = renderers[i].color;
            color.a = baseAlphas[i] * currentAlpha;
            renderers[i].color = color;
        }
    }

    private void SetCollidersEnabled(bool value)
    {
        if (colliders == null) return;

        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = value;
    }

    private void OnDisable()
    {
        // 组件被禁用时协程会中断，复位到当前 alpha，避免再次启用后卡在中间
        StopAllCoroutines();
        routine = null;
        SetAlpha(currentAlpha);
    }
}
