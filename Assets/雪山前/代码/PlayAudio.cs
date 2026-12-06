using UnityEngine;

/// <summary>
/// 播放音效：挂在物体上，由 InteractionTemplate 的 onInteract 调用 Play()。
/// 固定按 2D 播放（不随距离衰减），不做开关、不做循环。
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class PlayAudio : MonoBehaviour
{
    [Tooltip("要播放的音频，拖入 Assets/雪山前/其他内容合集/ciallo.wav")]
    public AudioClip clip;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();

        // 2D 音效，不随距离衰减
        source.spatialBlend = 0f;

        // 场景加载时 AudioSource 可能已经按 playOnAwake 放了一遍，这里彻底关掉
        source.playOnAwake = false;
        source.Stop();
    }

    /// <summary>在编辑器里添加/重置组件时，把 AudioSource 的“唤醒时播放”关掉。</summary>
    private void Reset()
    {
        AudioSource src = GetComponent<AudioSource>();
        if (src == null) return;

        src.playOnAwake = false;
        src.spatialBlend = 0f;
    }

    /// <summary>播放音效。在 Inspector 的 onInteract 里选这个方法。</summary>
    public void Play()
    {
        // 没在组件上指定就退回用 AudioSource 自带的 clip
        AudioClip target = clip != null ? clip : source.clip;

        if (target == null)
        {
            Debug.LogWarning($"{name}：没有指定 AudioClip，请在 PlayAudio 组件里拖入音频。", this);
            return;
        }

        source.PlayOneShot(target);
    }
}
