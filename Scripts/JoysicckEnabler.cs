using UnityEngine;

public class JoystickEnabler : MonoBehaviour
{
    [Header("References")]
    public GameObject joystick;
    public BallController ballController;
    
    [Header("Settings")]
    public float checkInterval = 0.3f;
    
    private float lastCheckTime = 0f;
    
    void Update()
    {
        // Verifică la fiecare interval pentru performance
        if (Time.time < lastCheckTime + checkInterval)
            return;
            
        lastCheckTime = Time.time;
        
        if (joystick != null && ballController != null)
        {
            // JOYSTICK ACTIV DOAR în aceste condiții:
            bool shouldBeActive = (ballController.inputMode == BallController.InputMode.Joystick) &&
                                 (GameManager.Instance != null) &&
                                 (GameManager.Instance.isGameStarted) &&
                                 (!GameManager.Instance.isPaused) &&
                                 (!GameManager.Instance.isGameOver);
            
            // Activează/dezactivează doar dacă starea s-a schimbat
            if (joystick.activeSelf != shouldBeActive)
            {
                joystick.SetActive(shouldBeActive);
                
                if (shouldBeActive)
                {
                    Debug.Log("🎮 Joystick ACTIVAT - Joc activ, mod Joystick");
                }
                else
                {
                    Debug.Log("⏸️ Joystick DEZACTIVAT - Nu suntem în joc activ");
                }
            }
        }
        else if (joystick != null && joystick.activeSelf)
        {
            // Safety fallback - dezactivează dacă referințele sunt null
            joystick.SetActive(false);
        }
    }
    
    // Funcție publică pentru a forța o verificare
    public void ForceCheck()
    {
        lastCheckTime = 0f;
    }
}