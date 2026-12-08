using UnityEngine;
using UnityEngine.EventSystems;

public static class AimInput
{
    public static void Tick() => Refresh();
    public const float StickAimDistance = 6f;   // how far ahead of the player the stick "points"
    const float DeadZone = 0.25f;

    public static bool UsingStick { get; private set; }

    static Vector2 _lastStickDir = Vector2.right;
    static Vector2 _lastMousePos;
    static int _frame = -1;

    // Left stick axes from Input Manager (same StickX / StickY as the camera)
    static void Refresh()
    {
        if (_frame == Time.frameCount) return;
        _frame = Time.frameCount;

        // Right stick axes from Input Manager
        Vector2 stick = new Vector2(Input.GetAxisRaw("RightStickX"), Input.GetAxisRaw("RightStickY"));
        bool stickActive = stick.magnitude > DeadZone;

        Vector2 mp = Input.mousePosition;
        bool mouseActive = (mp - _lastMousePos).sqrMagnitude > 1f || Input.GetMouseButton(0);
        _lastMousePos = mp;

        if (stickActive)
        {
            UsingStick = true;
            _lastStickDir = stick.normalized;   // keeps last direction when released
        }
        else if (mouseActive)
        {
            UsingStick = false;
        }
    }

    /// World point the player is aiming at.
    public static Vector3 GetAimWorldPoint(Camera cam, Vector3 origin)
    {
        Refresh();
        if (UsingStick)
        {
            Vector3 p = origin + (Vector3)(_lastStickDir * StickAimDistance);
            p.z = 0f;
            return p;
        }
        Vector3 w = cam.ScreenToWorldPoint(new Vector3(
            Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z));
        w.z = 0f;
        return w;
    }

    public static bool FireHeld     { get { Refresh(); return Input.GetMouseButton(0)     || Input.GetKey(KeyCode.JoystickButton5); } }     // RB
    public static bool FireDown     { get { Refresh(); return Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton5); } }
    public static bool ThrowDown    { get { return Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.JoystickButton1); } }               // B
    public static bool ReloadDown   { get { return Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.JoystickButton2); } }               // X
    public static bool PickUpDown   { get { return Input.GetKeyDown(KeyCode.JoystickButton0); } }                                              // A

    /// Only the mouse can be "over UI"; a stick never is.
    public static bool BlockedByUI =>
        !UsingStick && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
}