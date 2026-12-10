using UnityEngine;

public class DirectionController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] renderers;
    [SerializeField] private bool startFacingRight = true;

    public int Sign { get; private set; } = 1;
    public bool IsRight => Sign > 0;

    private StateMachine machine;
    private FaceRightState rightState;
    private FaceLeftState leftState;

    private void Awake()
    {
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<SpriteRenderer>(true);

        machine = new StateMachine();
        rightState = new FaceRightState(this);
        leftState = new FaceLeftState(this);
        machine.Initialize(startFacingRight ? (IState)rightState : leftState);
    }

    private void Update() => machine.Tick(Time.deltaTime);

    public void Request(int sign)
    {
        if (sign == 0) return;
        machine.ChangeState(sign > 0 ? (IState)rightState : leftState);
    }

    public void Apply(int sign)
    {
        Sign = sign > 0 ? 1 : -1;

        foreach (SpriteRenderer r in renderers)
            if (r != null) r.flipX = Sign < 0;
    }
}

public sealed class FaceRightState : State
{
    private readonly DirectionController controller;
    public FaceRightState(DirectionController controller) => this.controller = controller;
    public override void Enter() => controller.Apply(1);
}

public sealed class FaceLeftState : State
{
    private readonly DirectionController controller;
    public FaceLeftState(DirectionController controller) => this.controller = controller;
    public override void Enter() => controller.Apply(-1);
}
