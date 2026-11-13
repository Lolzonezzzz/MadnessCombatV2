using UnityEngine;

public class CrosshairScript : MonoBehaviour
{
    [Range(0, 100)]
    public float Value; // Current spread gap, in canvas units
    public float speed = 10f;

    public float margin;

    public RectTransform Top, Bottom, Left, Right, Center;

    private Camera _mainCamera;
    private GunManagement _gunManagement;
    private Canvas _canvas;

    void Start()
    {
        _mainCamera = Camera.main;
        _canvas = GetComponentInParent<Canvas>();
        FindGunManagement();
        Value = 0f;
    }

    void Update()
    {
        if (_gunManagement == null)
            FindGunManagement();

        // Size the crosshair from the equipped weapon's spread.
        Value = GetSpreadGapInCanvasUnits();

        // The lines live in canvas space, so move them with localPosition.
        // Using position here added world units to a UI element and made the
        // crosshair roughly 30x too wide.
        float target = margin + Value;
        float t = 1f - Mathf.Exp(-speed * Time.deltaTime);

        Vector2 center = Vector2.zero;
        if (Center != null)
            center = Center.localPosition;

        Vector2 top = Top.localPosition;
        top.y = Mathf.Lerp(top.y, center.y + target, t);
        Top.localPosition = top;

        Vector2 bottom = Bottom.localPosition;
        bottom.y = Mathf.Lerp(bottom.y, center.y - target, t);
        Bottom.localPosition = bottom;

        Vector2 left = Left.localPosition;
        left.x = Mathf.Lerp(left.x, center.x - target, t);
        Left.localPosition = left;

        Vector2 right = Right.localPosition;
        right.x = Mathf.Lerp(right.x, center.x + target, t);
        Right.localPosition = right;
    }

    void FixedUpdate()
    {
        if (_mainCamera == null)
            return;

        Vector3 mouseWorld = _mainCamera.ScreenToWorldPoint(new Vector3(
            Input.mousePosition.x, Input.mousePosition.y,
            -_mainCamera.transform.position.z));

        transform.position = mouseWorld;
    }

    private void FindGunManagement()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            _gunManagement = player.GetComponentInChildren<GunManagement>();
    }

    /// <summary>
    /// Half the width of the weapon's bullet cone at the mouse, in canvas units.
    /// The item data's spread is an angle in degrees, so the on-screen gap is
    /// tan(spread) * distance from the muzzle to the mouse, in pixels.
    /// </summary>
    private float GetSpreadGapInCanvasUnits()
    {
        if (_gunManagement == null || _gunManagement.aimPoint == null || _mainCamera == null)
            return 0f;

        if (_gunManagement.currentyHolding == null)
            return 0f;

        float spread = _gunManagement.currentyHolding.bulletSpread;
        if (spread <= 0f)
            return 0f;

        Vector2 muzzleScreen = _mainCamera.WorldToScreenPoint(_gunManagement.aimPoint.position);
        float distancePixels = Vector2.Distance(muzzleScreen, Input.mousePosition);
        float gapPixels = Mathf.Tan(spread * Mathf.Deg2Rad) * distancePixels;

        // Canvas units are pixels divided by the CanvasScaler scale factor.
        float canvasScale = _canvas != null ? _canvas.scaleFactor : 1f;
        if (canvasScale <= 0f)
            canvasScale = 1f;

        return gapPixels / canvasScale;
    }
}
