using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

// 挂在圆盘的触发区上，由同一物体的 Playable Director 播放过场。
[RequireComponent(typeof(PlayableDirector))]
public class BoxTimelineTrigger : MonoBehaviour
{

    [SerializeField] private Transform movingObject;    // 在 Inspector 中拖入动画轨道控制的机关物体，例如 BoxTrigger。

    private PlayableDirector director;    // 读取当前物体上的Timeline播放组件，后面用它播放、查看进度和停止。

    private bool hasPlayed;    // 记录机关是否已经触发，防止箱子反复进入时重播。

    private void Awake()
    {
        director = GetComponent<PlayableDirector>();    // 游戏开始时获取同一物体上的播放组件。
    }

    // 有碰撞体进入圆盘的触发区时，Unity 会调用这个方法。
    private void OnTriggerEnter(Collider other)
    {
        // 碰撞体可能在箱子的子物体上，通过它关联的刚体检查箱子本体。
        Rigidbody body = other.attachedRigidbody;

        // || 表示“或者”。下面任意一项成立，就用 return 结束这次触发处理。
        if (hasPlayed || body == null || !body.CompareTag("Box") ||  //（机关已经触发过；进来的碰撞体没有关联刚体；刚体所在物体的标签不是 Box)
            director.playableAsset == null || movingObject == null)  //( Director 的 Playable 栏还没指定资产；脚本的 Moving Object 栏还没拖入机关物体。）
            return;

        // 先记下“机关已经触发”，再启动协程。避免同一箱子的多个碰撞体各自启动一次过场。
        hasPlayed = true;
        StartCoroutine(PlayAndKeepFinalPose());
    }

    private IEnumerator PlayAndKeepFinalPose()
    {
        director.Play(); // 播放Timeline过场动画。

        // 还没播完，就等到下一帧再检查。（检查动画是否播完）
        while (director.time < director.duration) //判断「当前播放时间还小于总时长吗？」,没有播放完就继续等待
            yield return null;

        // 记住机关在动画末帧的位置、旋转和缩放。
        Vector3 position = movingObject.localPosition;
        Quaternion rotation = movingObject.localRotation;
        Vector3 scale = movingObject.localScale;

        // 确认动画播完后，结束 Timeline 的播放控制，等一帧后让过场镜头可以切回游戏镜头
        director.Stop();
        yield return null; 

        movingObject.SetLocalPositionAndRotation(position, rotation); // 让机关物体保持动画末帧的位置和旋转。
        movingObject.localScale = scale; // 让机关物体保持动画末帧的缩放。
    }
}
