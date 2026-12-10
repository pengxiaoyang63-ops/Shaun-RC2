using UnityEngine;

public class PlayerGroundCheck : MonoBehaviour
{
    public MainCharacterController MainCharacterController;

    // 这个物体上的 BoxCollider2D 必须勾 IsTrigger：
    // 它贴在脚底、会稍微陷进地板，如果参与物理碰撞，
    // 地板会把它往下顶、同时把身体的主碰撞体往上顶，
    // 同一个 Rigidbody2D 被两个方向相反的接触锁死，角色就卡在地板上跳不起来。
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            Grounded();
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            Grounded();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            MainCharacterController.Isgrounded = false;
        }
    }

    private void Grounded()
    {
        MainCharacterController.animator.SetInteger("Jump", 0);
        MainCharacterController.CurrentHeight = 0;
        MainCharacterController.Isgrounded = true;
        MainCharacterController.Jump = false;
    }
}
