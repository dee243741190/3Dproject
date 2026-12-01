using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public sealed class FootstepAnimationEvents : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    // 将 Animator 收到的脚步事件转发给玩家根物体。
    public void PlayFootstep()
    {
        if (player != null)
            player.PlayFootstep();
    }
}
