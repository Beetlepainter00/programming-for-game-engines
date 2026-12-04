using UnityEngine;
using UnityEngine.InputSystem;

public class agenttarget : MonoBehaviour
{
    private PlayerInput input = null;
    private InputAction clickaction = null;

    private void Awake()
    {
        input = new PlayerInput();
        clickaction = input.Player.Attack;
        clickaction.performed += OnMouseClick;
    }
    private void OnEnable()
    {
        input.Enable();
        clickaction.Enable();
    }


    private void OnDisable()
    {
        input.Disable();
        clickaction.Disable();
    }
    void OnMouseClick(InputAction.CallbackContext callbackContext)
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray cameraRay = Camera.main.ScreenPointToRay(mousePosition);
        RaycastHit hitinfo;
        if (Physics.Raycast(cameraRay, out hitinfo, 100.0f))
        {
            if (hitinfo.collider != null)
            {
                transform.position = hitinfo.point;
            }
        }
    }
}
