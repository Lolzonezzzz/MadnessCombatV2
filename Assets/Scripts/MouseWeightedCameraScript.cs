using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class MouseWeightedCameraScript : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField, Range(0f, 9f)] private float mouseWeight = 0.5f;
    [SerializeField, Tooltip("Max world-units the camera can shift toward the mouse, regardless of mouseWeight.")]
    private float maxOffset = 3f;

    private static MouseWeightedCameraScript _instance;

    private Vector3 _velocity = Vector3.zero;
    private Coroutine _findPlayerCoroutine;
    private float _cameraZ;                     

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        _cameraZ = transform.position.z;
    }

    void Start()
    {
        if (_instance != null && _instance != this) return;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            target = player.transform;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartFindingPlayer();
    }

    void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        target = null;
        _velocity = Vector3.zero;               
        StartFindingPlayer();
    }

    void StartFindingPlayer()
    {
        if (_findPlayerCoroutine != null)
            StopCoroutine(_findPlayerCoroutine);
        _findPlayerCoroutine = StartCoroutine(RetryFindPlayer());
    }

    IEnumerator RetryFindPlayer()
    {
        while (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                SetTarget(player.transform);
                Debug.Log($"Camera: Locked onto '{player.name}'");
            }
            else
            {
                yield return new WaitForSeconds(0.1f);
            }
            yield return null;
        }
        _findPlayerCoroutine = null;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        transform.position = new Vector3(target.position.x, target.position.y, _cameraZ);
        _velocity = Vector3.zero;
    }

    void LateUpdate()
    {
        if (EventSystem.current.IsPointerOverGameObject()){return;}
        if (!target)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                SetTarget(player.transform);
            else
                return;
        }

        Vector3 playerPos = new Vector3(target.position.x, target.position.y, 0f);

        Vector2 mp = Input.mousePosition;

        bool validMouse = !float.IsNaN(mp.x) && !float.IsNaN(mp.y) &&
                          !float.IsInfinity(mp.x) && !float.IsInfinity(mp.y) &&
                          mp.x >= 0 && mp.x <= Screen.width &&
                          mp.y >= 0 && mp.y <= Screen.height;

        Vector3 mouseOffset = Vector3.zero;

        if (validMouse)
        {
            float halfW = Screen.width * 0.5f;
            float halfH = Screen.height * 0.5f;
            Vector2 mouseDir = new Vector2(
                (mp.x - halfW) / halfW,
                (mp.y - halfH) / halfH
            );
            mouseDir = Vector2.ClampMagnitude(mouseDir, 1f);

            Vector3 rawOffset = new Vector3(mouseDir.x, mouseDir.y, 0f) * maxOffset * mouseWeight;
            mouseOffset = Vector3.ClampMagnitude(rawOffset, maxOffset);
            
            if (mouseDir.magnitude < 0.1f) mouseDir = Vector2.zero;
        }

        Vector3 desiredPosition = new Vector3(
            playerPos.x + mouseOffset.x,
            playerPos.y + mouseOffset.y,
            _cameraZ                                   
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref _velocity,
            1f / smoothSpeed
        );
        
        transform.position = new Vector3(transform.position.x, transform.position.y, _cameraZ);
        
        
    }
}