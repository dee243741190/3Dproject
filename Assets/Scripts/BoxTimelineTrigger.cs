using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

// 挂在圆盘的触发区上，由同一物体的 Playable Director 播放过场。
[RequireComponent(typeof(PlayableDirector))]
public class BoxTimelineTrigger : MonoBehaviour
{
    // 在 Inspector 中拖入动画轨道控制的机关物体，例如 BoxTrigger。
    [SerializeField] private Transform movingObject;

    private PlayableDirector director;
    // 记录机关是否已经触发，防止箱子反复进入时重播。
    private bool hasPlayed;

    private void Awake()
    {
        // 游戏开始时获取同一物体上的播放组件。
        director = GetComponent<PlayableDirector>();
    }

    // 有碰撞体进入圆盘的触发区时，Unity 会调用这个方法。
    private void OnTriggerEnter(Collider other)
    {
        // 碰撞体可能在箱子的子物体上，通过它关联的刚体检查箱子本体。
        Rigidbody body = other.attachedRigidbody;
        // 已触发、进入者不是箱子，或场景引用未配齐时，直接退出。
        if (hasPlayed || body == null || !body.CompareTag("Box") ||
            director.playableAsset == null || movingObject == null)
            return;

        // 先标记已触发，避免同一箱子的多个碰撞体各自启动一次过场。
        hasPlayed = true;
        StartCoroutine(PlayAndKeepFinalPose());
    }

    private IEnumerator PlayAndKeepFinalPose()
    {
        // 同一个 Timeline 会同步播放已绑定的镜头、动画和音效。
        director.Play();

        // Inspector 里的 Wrap Mode 设为 Hold，让 Timeline 到结尾后先停在末帧。
        // yield return null 会等到下一帧再检查，期间游戏继续运行。
        while (director.playableGraph.IsValid() && director.time < director.duration)
            yield return null;

        // 如果 Timeline 提前停止，播放图已释放，直接结束协程。
        if (!director.playableGraph.IsValid())
            yield break;

        // 从末帧读取相对于父物体的位置、旋转和缩放。重录动画后，这里会读到新的值。
        Vector3 endPosition = movingObject.localPosition;
        Quaternion endRotation = movingObject.localRotation;
        Vector3 endScale = movingObject.localScale;

        // 先停止 Timeline，把镜头交还给游戏相机，并等待它释放动画控制。
        director.Stop();
        yield return null;

        // 把末帧姿态写回机关，让它在过场结束后留在新状态。
        movingObject.SetLocalPositionAndRotation(endPosition, endRotation);
        movingObject.localScale = endScale;
    }
}
