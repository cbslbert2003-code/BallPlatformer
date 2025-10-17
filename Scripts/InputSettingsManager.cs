using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class InputSettingsManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Dropdown inputModeDropdown;
    public Slider sensitivitySlider;
    public Toggle invertTiltToggle;
    public Button applyButton;
    public Button backButton;

    [System.Serializable]
    public class InputSettings
    {
        public int inputMode = 0; // 0=Touch, 1=Tilt, 2=Keyboard, 3=Joystick
        public float sensitivity = 1.0f;
        public bool invertTilt = false;
    }

    private InputSettings currentSettings;
    private string savePath;

    public static InputSettingsManager Instance { get; private set; }

    // Event pentru when settings change
    public System.Action<InputSettings> OnSettingsChanged;

    void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeManager();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeManager()
    {
        savePath = Path.Combine(Application.persistentDataPath, "inputSettings.json");
        LoadSettings();

        // Setup UI listeners
        if (applyButton != null) applyButton.onClick.AddListener(ApplySettings);
        if (backButton != null) backButton.onClick.AddListener(OnBackButton);

        UpdateUI();
        Debug.Log("🎮 InputSettingsManager initialized");
    }

    void Start()
    {
        // Apply saved settings immediately on start
        ApplyCurrentSettings();
    }

    void UpdateUI()
    {
        if (inputModeDropdown != null)
            inputModeDropdown.value = currentSettings.inputMode;

        if (sensitivitySlider != null)
            sensitivitySlider.value = currentSettings.sensitivity;

        if (invertTiltToggle != null)
            invertTiltToggle.isOn = currentSettings.invertTilt;
    }

    void OnBackButton()
    {
        // Doar închide meniul, fără să reseteze setările
        CloseSettingsMenu();
        Debug.Log("🔙 Back to main menu");
    }

    public void ApplySettings()
    {
        // Salvează setările din UI
        if (inputModeDropdown != null)
            currentSettings.inputMode = inputModeDropdown.value;

        if (sensitivitySlider != null)
            currentSettings.sensitivity = sensitivitySlider.value;

        if (invertTiltToggle != null)
            currentSettings.invertTilt = invertTiltToggle.isOn;

        // Save to file
        SaveSettings();

        // Apply to game
        ApplyCurrentSettings();

        Debug.Log("✅ Settings applied and saved!");
        Debug.Log($"🎮 Mode: {GetInputModeName()}, Sensitivity: {currentSettings.sensitivity}, Invert Tilt: {currentSettings.invertTilt}");
    }

    void ApplyCurrentSettings()
    {
        // Notify other scripts
        OnSettingsChanged?.Invoke(currentSettings);

        // Update BallController if exists
        UpdateBallController();
    }

    void UpdateBallController()
    {
        BallController ballController = FindFirstObjectByType<BallController>();
        if (ballController != null)
        {
            // Convert input mode to BallController's enum - MAPPING CORECT
            switch (currentSettings.inputMode)
            {
                case 0:
                    ballController.inputMode = BallController.InputMode.Touch;
                    break;
                case 1:
                    ballController.inputMode = BallController.InputMode.Tilt;
                    break;
                case 2:
                    ballController.inputMode = BallController.InputMode.Keyboard;
                    break;
                case 3:
                    ballController.inputMode = BallController.InputMode.Joystick;
                    break;
            }

            // Apply sensitivity and invert settings
            ballController.joystickSensitivity = currentSettings.sensitivity;
            ballController.invertTilt = currentSettings.invertTilt;
        }
    }

    void CloseSettingsMenu()
    {
        // Ascunde meniul de setări
        GameObject settingsPanel = GameObject.Find("SettingsPanel");
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        // Activează meniul principal
        GameObject mainMenu = GameObject.Find("MainMenu");
        if (mainMenu != null)
        {
            mainMenu.SetActive(true);
        }
    }

    void SaveSettings()
    {
        try
        {
            string json = JsonUtility.ToJson(currentSettings, true);
            File.WriteAllText(savePath, json);
            Debug.Log("💾 Settings saved to: " + savePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("❌ Error saving settings: " + e.Message);
        }
    }

    void LoadSettings()
    {
        try
        {
            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);
                currentSettings = JsonUtility.FromJson<InputSettings>(json);
                Debug.Log("📂 Settings loaded from: " + savePath);
            }
            else
            {
                currentSettings = new InputSettings();
                Debug.Log("🆕 New settings created (default)");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("❌ Error loading settings: " + e.Message);
            currentSettings = new InputSettings();
        }
    }

    // Public getters
    public InputSettings GetCurrentSettings()
    {
        return currentSettings;
    }

    public string GetInputModeName()
    {
        return GetInputModeName(currentSettings.inputMode);
    }

    public string GetInputModeName(int modeIndex)
    {
        switch (modeIndex)
        {
            case 0: return "Touch";
            case 1: return "Tilt";
            case 2: return "Keyboard";
            case 3: return "Joystick";
            default: return "Unknown";
        }
    }

    // For external access
    public float GetSensitivity()
    {
        return currentSettings.sensitivity;
    }

    public bool GetInvertTilt()
    {
        return currentSettings.invertTilt;
    }

    public int GetInputMode()
    {
        return currentSettings.inputMode;
    }
}