using UnityEngine;
#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// 統一讀取「滑鼠左鍵 / 手機觸控」。
// 不管 Project Settings > Player > Active Input Handling 設成
// 「Input Manager (Old)」、「Input System Package (New)」或「Both」都能用，不用改程式。
// （不用掛在物件上，其他腳本直接呼叫。）
public static class PointerInput
{
    // 現在是否按著（滑鼠左鍵按住 或 手指碰著螢幕）
    // 有按著時，position 回傳螢幕座標
    public static bool IsPressed(out Vector2 position)
    {
        position = Vector2.zero;
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.touchCount > 0)
        {
            position = Input.GetTouch(0).position;
            return true;
        }
        if (Input.GetMouseButton(0))
        {
            position = Input.mousePosition;
            return true;
        }
#elif ENABLE_INPUT_SYSTEM
        var touch = Touchscreen.current;
        if (touch != null && touch.primaryTouch.press.isPressed)
        {
            position = touch.primaryTouch.position.ReadValue();
            return true;
        }
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.isPressed)
        {
            position = mouse.position.ReadValue();
            return true;
        }
#endif
        return false;
    }

    // 這一格「剛按下去」（點一下）才回傳 true
    public static bool WasPressedThisFrame()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) return true;
        return Input.GetMouseButtonDown(0);
#elif ENABLE_INPUT_SYSTEM
        var touch = Touchscreen.current;
        if (touch != null && touch.primaryTouch.press.wasPressedThisFrame) return true;
        var mouse = Mouse.current;
        return mouse != null && mouse.leftButton.wasPressedThisFrame;
#else
        return false;
#endif
    }
}
