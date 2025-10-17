using UnityEngine;

public class BallAppearance : MonoBehaviour
{
    [Header("Ball Materials")]
    public Material[] ballMaterials;
    
    [Header("Light Settings")]
    public float lightIntensity = 1.5f;
    public float lightRange = 3f;
    public Color lightColor = Color.yellow;
    
    private Light ballLight;
    
    void Start()
    {
        SetupBallAppearance();
    }
    
    void SetupBallAppearance()
    {
        // 1. Aplica material random mingii
        ApplyRandomMaterial();
        
        // 2. Adauga glow effect
        AddBallGlow();
        
        Debug.Log("🎨 Ball appearance setup complete!");
    }
    
    void ApplyRandomMaterial()
    {
        if (ballMaterials != null && ballMaterials.Length > 0)
        {
            // Alege un material random din lista
            int randomIndex = Random.Range(0, ballMaterials.Length);
            Material chosenMaterial = ballMaterials[randomIndex];
            
            // Aplica materialul pe mingea
            Renderer ballRenderer = GetComponent<Renderer>();
            if (ballRenderer != null)
            {
                ballRenderer.material = chosenMaterial;
                Debug.Log($"🎯 Applied material: {chosenMaterial.name}");
            }
            else
            {
                Debug.LogError("❌ No Renderer found on Ball!");
            }
        }
        else
        {
            Debug.LogWarning("⚠️ No ball materials assigned!");
        }
    }
    
    void AddBallGlow()
    {
        // Verifica daca exista deja un light
        ballLight = GetComponent<Light>();
        if (ballLight == null)
        {
            // Adauga un nou light
            ballLight = gameObject.AddComponent<Light>();
        }
        
        // Configureaza light-ul
        ballLight.type = LightType.Point;
        ballLight.range = lightRange;
        ballLight.intensity = lightIntensity;
        ballLight.color = lightColor;
        
        Debug.Log("💡 Ball glow effect added!");
    }
    
    // Optional: Metoda pentru a schimba materialul din cod
    public void ChangeMaterial(Material newMaterial)
    {
        Renderer ballRenderer = GetComponent<Renderer>();
        if (ballRenderer != null && newMaterial != null)
        {
            ballRenderer.material = newMaterial;
        }
    }
    
    // Optional: Metoda pentru a schimba glow-ul
    public void ChangeGlow(Color newColor, float newIntensity)
    {
        if (ballLight != null)
        {
            ballLight.color = newColor;
            ballLight.intensity = newIntensity;
        }
    }
}