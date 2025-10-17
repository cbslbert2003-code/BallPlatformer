using UnityEngine;
using TMPro;

public class InputTester : MonoBehaviour
{
    [Header("Debug UI")]
    public TMP_Text inputDebugText;
    public GameObject debugPanel;
    
    private BallController ballController;
    
    void Start()
    {
        ballController = FindFirstObjectByType<BallController>();
        
        if (debugPanel != null)
        {
            debugPanel.SetActive(true);
        }
        
        Debug.Log("🔧 InputTester initialized - Press 1,2,3,4 to switch modes");
    }
    
    void Update()
    {
        UpdateInputDebug();
        HandleTestCommands();
    }
    
    private void UpdateInputDebug()
    {
        if (inputDebugText == null || ballController == null) return;
        
        string debugInfo = $"=== INPUT TESTER ===\n";
        debugInfo += $"MODE: {ballController.inputMode}\n";
        debugInfo += $"Speed: {ballController.forwardSpeed:F1} | Jump: {ballController.baseJumpForce:F1}\n";
        debugInfo += $"Position: X={ballController.transform.position.x:F1}\n\n";
        
        // TOUCH INFO
        debugInfo += $"👆 TOUCH: {Input.touchCount} fingers\n";
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                debugInfo += $"  Finger {i}: {touch.position} | {touch.phase}\n";
            }
        }
        
        // TILT INFO
        debugInfo += $"\n📱 TILT/ACCEL:\n";
        debugInfo += $"  X: {Input.acceleration.x:F2} | Y: {Input.acceleration.y:F2} | Z: {Input.acceleration.z:F2}\n";
        
        // KEYBOARD
        debugInfo += $"\n⌨️ KEYBOARD:\n";
        debugInfo += $"  Horizontal: {Input.GetAxis("Horizontal"):F2}\n";
        debugInfo += $"  Space: {(Input.GetKey(KeyCode.Space) ? "PRESSED" : "released")}\n";
        
        // MOUSE
        debugInfo += $"\n🖱️ MOUSE:\n";
        debugInfo += $"  Position: {Input.mousePosition}\n";
        debugInfo += $"  Click: {(Input.GetMouseButton(0) ? "HOLDING" : "released")}\n";
        
        // TEST INFO
        debugInfo += $"\n🎮 TEST CONTROLS:\n";
        debugInfo += $"  1=Touch, 2=Tilt, 3=Keyboard, 4=Joystick\n";
        debugInfo += $"  Arrows=Move, Space=Jump\n";
        
        inputDebugText.text = debugInfo;
    }
    
    private void HandleTestCommands()
    {
        if (ballController == null) return;
        
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ballController.ChangeInputMode(0); // Touch
            Debug.Log("🔘 Switched to TOUCH mode - Click/Drag to move");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ballController.ChangeInputMode(1); // Tilt
            Debug.Log("🔘 Switched to TILT mode - Use arrows or tilt device");
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ballController.ChangeInputMode(2); // Keyboard
            Debug.Log("🔘 Switched to KEYBOARD mode - Use WASD/Arrows");
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            ballController.ChangeInputMode(3); // Joystick
            Debug.Log("🔘 Switched to JOYSTICK mode");
        }
        
        // Reset position for testing
        if (Input.GetKeyDown(KeyCode.R))
        {
            ballController.transform.position = new Vector3(0, 1, 0);
            Debug.Log("🔄 Player position reset");
        }
    }
}