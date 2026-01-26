using UnityEngine;
using UnityEngine.InputSystem;

public class CameraToggleMove : MonoBehaviour
{
    public InputActionReference toggleAction;
    public float xOffset = 20f;

    private Vector3 _startPosition;
    private Vector3 _endPosition;
    private bool _isAtEnd = false;

    private void Awake()
    {
        // 1. Record the starting position the moment the game begins
        _startPosition = transform.position;

        // 2. Calculate the destination based on that start point
        _endPosition = _startPosition + new Vector3(xOffset, 0, 0);
    }

    private void OnEnable()
    {
        toggleAction.action.Enable();
        toggleAction.action.performed += OnTogglePressed;
    }

    private void OnDisable()
    {
        toggleAction.action.performed -= OnTogglePressed;
    }

    private void OnTogglePressed(InputAction.CallbackContext context)
    {
        if (!_isAtEnd)
        {
            // Move to the offset position
            transform.position = _endPosition;
            _isAtEnd = true;
        }
        else
        {
            // Move back to the original spot
            transform.position = _startPosition;
            _isAtEnd = false;
        }

        Debug.Log(_isAtEnd ? "Moved to End" : "Returned to Start");
    }
}