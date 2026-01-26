using UnityEngine;
using UnityEngine.InputSystem;

public class LightSwitch : MonoBehaviour
{
    public InputActionReference action;
    private Light _light;
    
    private void Awake()
    {
        _light = GetComponent<Light>();
    }

    private void ChangeColor(InputAction.CallbackContext context)
    {
        if (_light != null)
        {
            // Random.ColorHSV() generates a random color across the full spectrum
            _light.color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
        }
    }

    private void OnEnable()
    {
        action.action.Enable();
        action.action.performed += ChangeColor;
    }

    private void OnDisable()
    {
        action.action.performed -= ChangeColor;
    }
}
