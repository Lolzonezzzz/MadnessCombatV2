using UnityEngine;
using UnityEngine.UI;

public class CrosshairScript : MonoBehaviour
{
    [Range(0, 100)]
    public float Value; // Current spread gap, in canvas units
    public float speed = 10f;

    public float margin;

    public RectTransform Top, Bottom, Left, Right, Center, SpreadCenter, CircleRadius;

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
        
        if (!_gunManagement.heldGunId) return;
        switch (_gunManagement.heldGunId.crosshairs)
        {
            case ItemData.Crosshairs.Circle:
                UpdateCircleRadius();
                CircleRadius.GetComponent<Image>().enabled = true;
                Top.GetComponent<RawImage>().enabled = false;
                Bottom.GetComponent<RawImage>().enabled = false;
                Left.GetComponent<RawImage>().enabled = false;
                Right.GetComponent<RawImage>().enabled = false;
                SpreadCenter.GetComponent<RawImage>().enabled = false;
                break;
            case ItemData.Crosshairs.Cross:
                UpdateSpreadCenter();
                CircleRadius.GetComponent<Image>().enabled = false;
                Top.GetComponent<RawImage>().enabled = true;
                Bottom.GetComponent<RawImage>().enabled = true;
                Left.GetComponent<RawImage>().enabled = true;
                Right.GetComponent<RawImage>().enabled = true;
                SpreadCenter.GetComponent<RawImage>().enabled = true;
                break;
        }
    }

    private void FindGunManagement()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            _gunManagement = player.transform.parent.GetComponentInChildren<GunManagement>();
    }


    float GetCanvasUnitsForAngle(float angleDegrees) // calculates the distance from the camera and multiplies the value by it as well
    {
        Vector2 muzzleScreen = _mainCamera.WorldToScreenPoint(_gunManagement.aimPoint.transform.position);
        float distancePixels = Vector2.Distance(muzzleScreen, Input.mousePosition);
        float gapPixels = Mathf.Tan(angleDegrees * Mathf.Deg2Rad) * distancePixels;

        // Canvas units are pixels divided by the CanvasScaler scale factor.
        float canvasScale = _canvas != null ? _canvas.scaleFactor : 1f;
        if (canvasScale <= 0f)
            canvasScale = 1f;

        return gapPixels / canvasScale;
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

        if (_gunManagement.heldGunId == null)
            return 0f;

        float spread = _gunManagement.heldGunId.bulletSpread;
        if (spread <= 0f)
            return 0f;
        return GetCanvasUnitsForAngle(spread);
    }

    void UpdateSpreadCenter()
    {
        if (SpreadCenter == null || _gunManagement == null) return;

        float signedAngle = Mathf.DeltaAngle(0f, _gunManagement.finalSpreadAngle);

        float offset = GetCanvasUnitsForAngle(signedAngle);
        SpreadCenter.localPosition = new Vector2(0f, offset);
    }

    void UpdateCircleRadius()
    {
        if (CircleRadius == null || _gunManagement == null) return;

        float spread = _gunManagement.heldGunId.bulletSpread;
        float finalSpread = GetCanvasUnitsForAngle(spread + 2);
        print(finalSpread);
        CircleRadius.sizeDelta = new Vector2(finalSpread, finalSpread);
    }
}
