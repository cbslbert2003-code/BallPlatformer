using UnityEngine;
using TMPro;

public class RightHalfTouchJump : MonoBehaviour
{
    [Header("Settings")]
    public float touchAreaWidth = 0.5f; // Jumătate din ecran
    public bool showDebugArea = true;
    public Color debugAreaColor = new Color(1f, 0f, 0f, 0.3f);
    
    [Header("Debug UI")]
    public TMP_Text touchDebugText;
    
    private BallController ballController;
    private Rect rightHalfRect;
    private bool isEnabled = true;

    void Start()
    {
        ballController = FindFirstObjectByType<BallController>();
        
        // Calculează zona de touch (jumătatea dreaptă a ecranului)
        CalculateTouchArea();
        
        Debug.Log("🎮 RightHalfTouchJump initialized");
        Debug.Log($"📱 Touch area: {rightHalfRect}");
        Debug.Log("👉 Tap RIGHT HALF of screen to JUMP!");
    }

    void Update()
    {
        if (!isEnabled || ballController == null) return;
        
        HandleTouchInput();
        UpdateDebugInfo();
    }

    private void CalculateTouchArea()
    {
        float screenHeight = Screen.height;
        float screenWidth = Screen.width;
        float areaWidth = screenWidth * touchAreaWidth;
        
        rightHalfRect = new Rect(screenWidth - areaWidth, 0, areaWidth, screenHeight);
    }

    private void HandleTouchInput()
    {
        // Procesează input de mouse în editor
        if (Application.isEditor || !Application.isMobilePlatform)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 touchPos = Input.mousePosition;
                if (IsInRightHalf(touchPos))
                {
                    ExecuteJump();
                    Debug.Log($"🖱️ Mouse jump at: {touchPos}");
                }
            }
        }
        
        // Procesează touch input pe device
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began && IsInRightHalf(touch.position))
                {
                    ExecuteJump();
                    Debug.Log($"📱 Touch jump - Finger: {i} at: {touch.position}");
                    break; // Doar primul touch din zona dreaptă
                }
            }
        }
    }

    private bool IsInRightHalf(Vector2 screenPosition)
    {
        CalculateTouchArea(); // Recalculează pentru resize
        return rightHalfRect.Contains(screenPosition);
    }

    private void ExecuteJump()
    {
        if (ballController != null)
        {
            // Încearcă UIJump, apoi Jump ca fallback
            var method = ballController.GetType().GetMethod("UIJump");
            if (method != null)
            {
                method.Invoke(ballController, null);
            }
            else
            {
                ballController.Jump();
            }
        }
    }

    private void UpdateDebugInfo()
    {
        if (touchDebugText != null)
        {
            string debugInfo = "🎮 RIGHT HALF JUMP\n";
            debugInfo += $"Enabled: {isEnabled}\n";
            debugInfo += $"Area: {rightHalfRect.width:F0}x{rightHalfRect.height:F0}\n";
            
            // Arată touch-uri active
            if (Input.touchCount > 0)
            {
                debugInfo += $"Fingers: {Input.touchCount}\n";
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    bool inZone = IsInRightHalf(touch.position);
                    debugInfo += $"Finger {i}: {touch.position} {(inZone ? "🎯" : "⬅️")}\n";
                }
            }
            else if (Input.GetMouseButton(0))
            {
                bool inZone = IsInRightHalf(Input.mousePosition);
                debugInfo += $"Mouse: {Input.mousePosition} {(inZone ? "🎯" : "⬅️")}\n";
            }
            else
            {
                debugInfo += "👉 Tap RIGHT side to JUMP!\n";
            }
            
            touchDebugText.text = debugInfo;
        }
    }

    // Funcții publice pentru control
    public void EnableJump() => isEnabled = true;
    public void DisableJump() => isEnabled = false;
    public void SetTouchAreaWidth(float width) 
    { 
        touchAreaWidth = Mathf.Clamp01(width); 
        CalculateTouchArea();
    }

    // Debug visualization
    void OnDrawGizmos()
    {
        if (!showDebugArea) return;
        
        // Desenează zona de touch în Scene view
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 bottomLeft = cam.ScreenToWorldPoint(new Vector3(rightHalfRect.x, 0, 10));
            Vector3 topRight = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 10));
            
            Gizmos.color = debugAreaColor;
            Gizmos.DrawCube(new Vector3((bottomLeft.x + topRight.x) / 2, (bottomLeft.y + topRight.y) / 2, 0),
                           new Vector3(topRight.x - bottomLeft.x, topRight.y - bottomLeft.y, 0.1f));
        }
    }
}