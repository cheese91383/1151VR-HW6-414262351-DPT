using UnityEngine;

// 掉落物控制器（掛在 Apple、Bomb 兩個 Prefab 上，兩個共用同一支）
// 1. 從上方往下掉
// 2. 掉到舞台下方（畫面外）就自動 Destroy
// 3. 被籐籃接住時由 BasketController 呼叫 Caught()
public class ItemController : MonoBehaviour
{
    [Tooltip("掉落速度（公尺/秒）。產生器產生物品時會覆蓋這個值。")]
    public float dropSpeed = 3f;

    [Tooltip("低於這個高度就刪除（舞台表面是 0）")]
    public float destroyY = -1f;

    [Tooltip("掉落時自轉的速度（度/秒），0 = 不轉")]
    public float spinSpeed = 90f;

    void Update()
    {
        // 往下移動（用 Space.World，物品自轉也不影響掉落方向）
        transform.Translate(0f, -dropSpeed * Time.deltaTime, 0f, Space.World);
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);

        // 掉出畫面（低於舞台）→ 刪除自己
        if (transform.position.y < destroyY)
            Destroy(gameObject);
    }

    // 被籐籃接住
    public void Caught()
    {
        Destroy(gameObject);
    }
}
