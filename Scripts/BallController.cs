using UnityEngine;
using TMPro;
using System.Collections;

public class BallController : MonoBehaviour
{
    public enum InputMode { Touch, Tilt, Keyboard, Joystick }
    
    [Header("Movement Settings")]
    public float forwardSpeed = 5f;
    public float maxSpeed = 15f;
    public float lateralSpeed = 10f;
    public bool invertTilt = false;
    public float joystickSensitivity = 1.0f;

    [Header("Jump Settings")]
    public float baseJumpForce = 7f;
    public float maxJumpForce = 10f;
    public float jumpCooldown = 0.5f;

    [Header("Dynamic Difficulty")]
    public float speedIncreaseInterval = 30f;
    public float jumpIncreaseInterval = 45f;

    [Header("Debug UI")]
    public TMP_Text touchDebugText;
    public TMP_Text tiltDebugText;

    [Header("Control")]
    private UIManager uiManager;
    private Rigidbody rb;
    public InputMode inputMode = InputMode.Keyboard;

    private bool isAlive = false;
    private float currentJumpForce;
    private float difficultyTimer = 0f;
    private float lastJumpTime = 0f;
    private int jumpCount = 0;

    // Proprietăți publice
    public float CurrentJumpForce => currentJumpForce;
    public float CurrentSpeed => forwardSpeed;
    public int JumpCount => jumpCount;
    public bool IsAlive => isAlive;

    private InputSettingsManager settingsManager;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        uiManager = FindFirstObjectByType<UIManager>();
        currentJumpForce = baseJumpForce;
        
        // FORȂȂȂ load settings - mai agresiv
        StartCoroutine(ForceLoadSettings());
            
        Debug.Log("🎮 BallController initialized - NO Joystick Pack dependency");
    }

    private void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        if (settingsManager != null)
        {
            settingsManager.OnSettingsChanged -= OnSettingsChanged;
        }
    }

    private void Update()
    {
        if (!isAlive) return;

        // VERIFICARE EXTRA: asigură-te că setările sunt aplicate
        if (settingsManager == null)
        {
            settingsManager = InputSettingsManager.Instance;
            if (settingsManager != null)
            {
                // Re-subscribe și re-aplică setările
                settingsManager.OnSettingsChanged += OnSettingsChanged;
                InputSettingsManager.InputSettings settings = settingsManager.GetCurrentSettings();
                ApplySettings(settings);
            }
        }

        UpdateDynamicDifficulty();
        
        // Update debug UI
        if (inputMode == InputMode.Touch)
            UpdateTouchDebug();
        if (inputMode == InputMode.Tilt)
            UpdateTiltDebug();
        
        // JUMP CU SPACE - FĂRĂ RESTRICȚII
        if (Input.GetKeyDown(KeyCode.Space) && Time.time > lastJumpTime + jumpCooldown)
        {
            Jump();
        }
        
        // Quick switch between modes for testing
        if (Input.GetKeyDown(KeyCode.Alpha1)) ChangeInputMode(0); // Touch
        if (Input.GetKeyDown(KeyCode.Alpha2)) ChangeInputMode(1); // Tilt
        if (Input.GetKeyDown(KeyCode.Alpha3)) ChangeInputMode(2); // Keyboard
        if (Input.GetKeyDown(KeyCode.Alpha4)) ChangeInputMode(3); // Joystick
    }

    private void FixedUpdate()
    {
        if (!isAlive) return;
        if (GameManager.Instance != null && GameManager.Instance.isPaused) return;
            
        switch (inputMode)
        {
            case InputMode.Keyboard:
                HandleKeyboardControl();
                break;
            case InputMode.Joystick:
                HandleJoystickControl();
                break;
            case InputMode.Touch:
                HandleTouchControl();
                break;
            case InputMode.Tilt:
                HandleTiltControl();
                break;
        }
    }

    // ========== SETTINGS MANAGEMENT ==========
    private System.Collections.IEnumerator ForceLoadSettings()
    {
        // Așteaptă un cadru să se inițializeze totul
        yield return null;
        
        Debug.Log("🔄 Starting forced settings load...");
        
        // Încearcă de mai multe ori să găsească SettingsManager
        for (int i = 0; i < 10; i++) // 10 încercări
        {
            settingsManager = InputSettingsManager.Instance;
            if (settingsManager != null)
            {
                InputSettingsManager.InputSettings settings = settingsManager.GetCurrentSettings();
                ApplySettings(settings);
                
                // Subscribe to future changes
                settingsManager.OnSettingsChanged += OnSettingsChanged;
                
                Debug.Log($"✅ Settings loaded on attempt {i + 1}: {inputMode}, Sens: {joystickSensitivity}, Invert: {invertTilt}");
                yield break; // Ieși din corutină
            }
            
            Debug.Log($"⏳ SettingsManager not found, attempt {i + 1}/10");
            yield return new WaitForSeconds(0.1f); // Așteaptă 0.1 secunde
        }
        
        // Dacă ajunge aici, nu a găsit SettingsManager
        Debug.LogWarning("❌ InputSettingsManager not found after 10 attempts, using default settings");
        ApplyDefaultSettings();
    }

    void ApplyDefaultSettings()
    {
        // Setări default dacă nu găsește SettingsManager
        inputMode = InputMode.Keyboard;
        joystickSensitivity = 1.0f;
        invertTilt = false;
        Debug.Log("⚙️ Default settings applied");
    }

    void OnSettingsChanged(InputSettingsManager.InputSettings newSettings)
    {
        ApplySettings(newSettings);
        Debug.Log($"🔄 Settings changed in real-time: {inputMode}");
    }

    void ApplySettings(InputSettingsManager.InputSettings settings)
    {
        // CONVERSIE CORECTĂ între InputSettings și BallController
        switch (settings.inputMode)
        {
            case 0: inputMode = InputMode.Touch; break;
            case 1: inputMode = InputMode.Tilt; break;
            case 2: inputMode = InputMode.Keyboard; break;
            case 3: inputMode = InputMode.Joystick; break;
        }
        
        joystickSensitivity = settings.sensitivity;
        invertTilt = settings.invertTilt;
        
        Debug.Log($"🎮 Settings applied to BallController: {inputMode}, Sens: {joystickSensitivity}, Invert: {invertTilt}");
    }

    // ========== INPUT HANDLING ==========
    private void HandleKeyboardControl()
    {
        float moveHorizontal = Input.GetAxis("Horizontal") * lateralSpeed;
        rb.linearVelocity = new Vector3(moveHorizontal, rb.linearVelocity.y, forwardSpeed);
    }

    private void HandleJoystickControl()
    {
        if (GameManager.Instance != null && GameManager.Instance.isPaused)
            return;
        
        float horizontalInput = 0f;
        
        // 1. Încearcă EDITOR JOYSTICK mai întâi
        EditorJoystick editorJoystick = FindFirstObjectByType<EditorJoystick>();
        if (editorJoystick != null && editorJoystick.IsActive())
        {
            float rawInput = editorJoystick.GetHorizontalInput();
            horizontalInput = rawInput * lateralSpeed * joystickSensitivity;
            Debug.Log($"🎮 EditorJoystick Input: {rawInput:F2} × Sens: {joystickSensitivity} = {horizontalInput:F2}");
        }
        // 2. FALLBACK cu săgeți în Editor
        else
        {
            float rawInput = Input.GetAxis("Horizontal");
            horizontalInput = rawInput * lateralSpeed * joystickSensitivity;
            if (Mathf.Abs(rawInput) > 0.1f)
            {
                Debug.Log($"⌨️ Joystick Mode Keyboard Fallback: {rawInput:F2} × Sens: {joystickSensitivity} = {horizontalInput:F2}");
            }
        }
        
        rb.linearVelocity = new Vector3(horizontalInput, rb.linearVelocity.y, forwardSpeed);
    }

    private void HandleTouchControl()
    {
        // WORKS WITH MOUSE IN EDITOR + TOUCH ON DEVICE
        if (Input.GetMouseButton(0) || Input.touchCount > 0)
        {
            Vector3 inputPos = Input.mousePosition;
            
            // Dacă e touch, folosește prima atingere
            if (Input.touchCount > 0)
            {
                inputPos = Input.GetTouch(0).position;
            }
            
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(inputPos.x, inputPos.y, 10f));
            float targetX = worldPos.x;
            
            // Aplică sensitivity la mișcare
            float sensitivityMultiplier = Mathf.Clamp(joystickSensitivity, 0.5f, 3f);
            
            // Mișcare smooth către țintă
            rb.linearVelocity = new Vector3((targetX - transform.position.x) * lateralSpeed * sensitivityMultiplier, rb.linearVelocity.y, forwardSpeed);
        }
    }

    private void HandleTiltControl()
    {
        float tiltX = 0f;
        
        // ON MOBILE - folosește accelerometrul
        if (Application.isMobilePlatform)
        {
            tiltX = Input.acceleration.x * (invertTilt ? -1 : 1);
        }
        // IN EDITOR - folosește săgețile pentru simulare
        else
        {
            if (Input.GetKey(KeyCode.LeftArrow)) tiltX = -1f;
            if (Input.GetKey(KeyCode.RightArrow)) tiltX = 1f;
            
            // SAU folosește mouse movement
            tiltX += Input.GetAxis("Mouse X") * 0.5f;
            tiltX = Mathf.Clamp(tiltX, -1f, 1f);
        }
        
        // Aplică sensitivity la tilt
        float sensitivityMultiplier = Mathf.Clamp(joystickSensitivity, 0.5f, 3f);
        float moveHorizontal = tiltX * lateralSpeed * sensitivityMultiplier;
        
        rb.linearVelocity = new Vector3(moveHorizontal, rb.linearVelocity.y, forwardSpeed);
    }

    // ========== GAMEPLAY LOGIC ==========
    private void UpdateDynamicDifficulty()
    {
        difficultyTimer += Time.deltaTime;
        
        if (difficultyTimer >= speedIncreaseInterval && forwardSpeed < maxSpeed)
        {
            forwardSpeed += 0.5f;
            difficultyTimer = 0f;
            Debug.Log($"🚀 Viteza: {forwardSpeed:F1}");
        }
        
        // Crește jump force dinamic
        if (difficultyTimer >= jumpIncreaseInterval && currentJumpForce < maxJumpForce)
        {
            currentJumpForce += 0.5f;
            currentJumpForce = Mathf.Min(currentJumpForce, maxJumpForce);
            Debug.Log($"🦘 Jump Force: {currentJumpForce:F1}");
        }
    }

    private void UpdateTouchDebug()
    {
        if (touchDebugText != null)
        {
            string debugInfo = $"🎯 TOUCH MODE\n";
            debugInfo += $"Jumps: {jumpCount}\n";
            debugInfo += $"Sensitivity: {joystickSensitivity:F1}\n";
            
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    debugInfo += $"Finger {i}: {touch.position} | {touch.phase}\n";
                }
            }
            else if (Input.GetMouseButton(0))
            {
                debugInfo += $"🖱️ Mouse: {Input.mousePosition}\n";
            }
            else
            {
                debugInfo += "👉 Tap & Drag to move\n";
            }
            
            debugInfo += $"🦘 Right side = JUMP | Left side = MOVE\n";
            
            touchDebugText.text = debugInfo;
        }
    }

    private void UpdateTiltDebug()
    {
        if (tiltDebugText != null)
        {
            Vector3 acceleration = Input.acceleration;
            string debugInfo = $"📱 TILT MODE\n";
            debugInfo += $"Jumps: {jumpCount}\n";
            debugInfo += $"Accel: X={acceleration.x:F2}\n";
            debugInfo += $"Invert: {invertTilt}\n";
            debugInfo += $"Sensitivity: {joystickSensitivity:F1}\n";
            
            if (!Application.isMobilePlatform)
            {
                debugInfo += "🎮 EDITOR: Use LEFT/RIGHT arrows\n";
            }
            else
            {
                debugInfo += "📱 DEVICE: Tilt phone left/right\n";
            }
            
            debugInfo += $"🦘 SPACE = JUMP | Right side = JUMP\n";
            
            tiltDebugText.text = debugInfo;
        }
    }

    public void Jump()
    {
        if (isAlive && Time.time > lastJumpTime + jumpCooldown)
        {
            // JUMP FĂRĂ RESTRICȚII - oricând, oriunde!
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, currentJumpForce, rb.linearVelocity.z);
            lastJumpTime = Time.time;
            jumpCount++;
            
            Debug.Log($"🦘 JUMP #{jumpCount} - Force: {currentJumpForce:F1}");
        }
        else if (Time.time <= lastJumpTime + jumpCooldown)
        {
            float remainingCooldown = (lastJumpTime + jumpCooldown) - Time.time;
            Debug.Log($"⏳ Jump cooldown: {remainingCooldown:F1}s remaining");
        }
    }

    public void StartRunning()
    {
        isAlive = true;
        jumpCount = 0;
        rb.linearVelocity = new Vector3(0, 0, forwardSpeed);
        Debug.Log("🎮 StartRunning - READY!");
    }

    public void Die()
    {
        isAlive = false;
        rb.linearVelocity = Vector3.zero;
        if (uiManager != null) uiManager.ShowGameOver();
        
        Debug.Log($"💀 Game Over - Total Jumps: {jumpCount}");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle")) 
        {
            Die();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PowerUp") && ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ActivateMultiplier(1f, 5f);
            other.gameObject.SetActive(false);
            Debug.Log("✨ PowerUp collected!");
        }
    }

    public void ChangeInputMode(int modeIndex)
    {
        inputMode = (InputMode)modeIndex;
        Debug.Log($"🔘 Input mode changed to: {inputMode}");
        
        // Update debug text visibility
        if (touchDebugText != null) 
            touchDebugText.gameObject.SetActive(inputMode == InputMode.Touch);
        if (tiltDebugText != null) 
            tiltDebugText.gameObject.SetActive(inputMode == InputMode.Tilt);
    }
    
    // Funcție pentru butonul de jump din UI
    public void UIJump()
    {
        Jump();
    }
}