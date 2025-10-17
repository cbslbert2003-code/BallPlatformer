using UnityEngine;
using UnityEngine.EventSystems;

public class SimpleJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    public float maxDistance = 100f;
    
    private Vector2 startPos;
    private bool isDragging = false;
    
    void Start()
    {
        startPos = transform.position;
        Debug.Log("🎮 SimpleJoystick ready!");
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        Debug.Log("🎯 Joystick pressed");
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        
        Vector2 touchPos = eventData.position;
        Vector2 direction = (touchPos - startPos);
        
        // Limitează distanța
        if (direction.magnitude > maxDistance)
        {
            direction = direction.normalized * maxDistance;
        }
        
        // Mișcă handle-ul
        if (handle != null)
        {
            handle.position = startPos + direction;
        }
        
        float horizontalInput = direction.x / maxDistance;
        Debug.Log($"🎮 Joystick Input: {horizontalInput:F2}");
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        
        // Resetează handle-ul
        if (handle != null)
        {
            handle.position = startPos;
        }
        
        Debug.Log("🎯 Joystick released");
    }
}