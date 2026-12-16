using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControl : MonoBehaviour
{
    private const string WalkState = "Base Layer.Walk";
    private const float AirborneSpeedThreshold = 0.1f;

    public StoryUILogOut storyUILogOut;
    public bool FollowPlayer;
    public Transform Playertransform;

    [Min(0f)] public float FollowSpeed = 5f;
    [Min(0f)] public float WalkFollowSpeed = 10f;
    public float LookAhead = 5f;
    [Min(0f)] public float VerticalLookDistance = 3f;

    public float CamX;
    public float CamY;
    public float PlayerX;
    public float PlayerY;
    public float CamIndex;
    public bool fixY;
    public bool fixX;

    private Animator playerAnimator;
    private DirectionController playerDirection;
    private Movement playerMovement;
    private Rigidbody2D playerBody;

    private int verticalLook;
    private float? previousPlayerX;
    private float verticalLookOffset;
    private bool wasAirborne;

    private void OnEnable()
    {
        previousPlayerX = null;
        verticalLookOffset = 0f;
        wasAirborne = false;
        SaveManager.OnSaveDataLoaded += SnapToPlayer;
    }

    private void OnDisable()
    {
        SaveManager.OnSaveDataLoaded -= SnapToPlayer;
    }

    private void Start()
    {
        BindPlayer();

        GameObject storyObject = GameObject.Find("StoryUILogOuter");
        if (storyObject != null)
            storyUILogOut = storyObject.GetComponent<StoryUILogOut>();

        FollowPlayer = true;
        CamIndex = 0.5f;
    }

    private void Update()
    {
        verticalLook = ReadVerticalLook(Keyboard.current);
    }

    private void LateUpdate()
    {
        if (Playertransform == null) return;

        FollowPlayer = storyUILogOut == null || !storyUILogOut.StoryPlay;
        SetPosition(FollowPlayer ? GetFollowFactor() : 1f);
    }

    private void BindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            Playertransform = player.transform;
        else
            Debug.LogWarning($"{name}：未找到 Tag 为 Player 的对象，镜头无法跟随。", this);

        if (Playertransform == null) return;

        playerAnimator = Playertransform.GetComponentInParent<Animator>();
        playerDirection = Playertransform.GetComponentInParent<DirectionController>();

        // GroundChecker 也可能带有 Player 标签，跟随角色本体。
        if (playerDirection != null) Playertransform = playerDirection.transform;
        else if (playerAnimator != null) Playertransform = playerAnimator.transform;

        playerMovement = Playertransform.GetComponentInParent<Movement>();
        playerBody = Playertransform.GetComponentInParent<Rigidbody2D>();
    }

    private static int ReadVerticalLook(Keyboard keyboard)
    {
        if (keyboard == null || keyboard.wKey.isPressed == keyboard.sKey.isPressed) return 0;

        var lookKey = keyboard.wKey.isPressed ? keyboard.wKey : keyboard.sKey;
        foreach (var key in keyboard.allKeys)
        {
            if (key != lookKey && key.isPressed) return 0;
        }

        return lookKey == keyboard.wKey ? 1 : -1;
    }

    private float GetFollowFactor()
    {
        bool isWalking = playerAnimator != null &&
                         playerAnimator.GetCurrentAnimatorStateInfo(0).IsName(WalkState);
        float speed = isWalking ? WalkFollowSpeed : FollowSpeed;
        return 1f - Mathf.Exp(-speed * Time.deltaTime);
    }

    private void SnapToPlayer()
    {
        if (Playertransform == null) return;
        FollowPlayer = true;
        SetPosition(1f);
    }

    private void SetPosition(float followFactor)
    {
        Vector3 playerPosition = Playertransform.position;
        PlayerX = playerPosition.x;
        PlayerY = playerPosition.y;

        Vector3 position = transform.position;
        Vector2 target = FollowPlayer
            ? new Vector2(GetLookAheadX(), FollowVertical(position.y, followFactor))
            : GetStoryTarget();

        if (!fixX) position.x = FollowHorizontal(position.x, target.x, followFactor);
        if (!fixY) position.y = target.y;
        previousPlayerX = PlayerX;
        transform.position = position;
    }

    private float GetLookAheadX()
    {
        float direction = playerDirection != null
            ? playerDirection.Sign
            : (Playertransform.localScale.x < 0f ? -1f : 1f);
        return PlayerX + direction * LookAhead;
    }

    private float FollowHorizontal(float currentX, float targetX, float factor)
    {
        if (FollowPlayer && previousPlayerX.HasValue && factor < 1f)
            currentX += PlayerX - previousPlayerX.Value;

        return currentX + (targetX - currentX) * factor;
    }

    private float FollowVertical(float currentY, float factor)
    {
        bool airborne = (playerMovement != null && !playerMovement.onground) ||
                        (playerBody != null && Mathf.Abs(playerBody.velocity.y) > AirborneSpeedThreshold);
        // 落地当帧仍然同步，避免最后一段下落变成缓慢追赶。
        float yCamIndex = (airborne || wasAirborne) ? 0f : 1f - factor;
        wasAirborne = airborne;

        float baseY = currentY - verticalLookOffset;
        float targetOffset = verticalLook * VerticalLookDistance;
        verticalLookOffset += (targetOffset - verticalLookOffset) * factor;
        return ApplyCamIndex(PlayerY, baseY, yCamIndex) + verticalLookOffset;
    }

    private Vector2 GetStoryTarget()
    {
        wasAirborne = false;
        verticalLookOffset = 0f;
        float targetX = ApplyCamIndex(PlayerX, CamX, CamIndex);
        float targetY = ApplyCamIndex(PlayerY, CamY, CamIndex);
        return new Vector2(targetX, targetY);
    }

    private static float ApplyCamIndex(float target, float reference, float index)
    {
        return target + (reference - target) * index;
    }
}
