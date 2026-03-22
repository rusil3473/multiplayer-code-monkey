using System;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    private InputSystem_Actions inputActions;

    public event EventHandler OnInteractAction;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Player.Enable();

        inputActions.Player.Interact.performed += Interact_performed;

    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        Debug.Log("Interact performed");
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementVectorNomalized() {
        Vector2 movement = inputActions.Player.Move.ReadValue<Vector2>();
        if (Input.GetKey(KeyCode.W)) 
        {
            movement.y = 1;
        }
        if (Input.GetKey(KeyCode.S))
        {
            movement.y = -1;
        }
        if (Input.GetKey(KeyCode.A))
        {
            movement.x = -1;
        }
        if (Input.GetKey(KeyCode.D))
        {
            movement.x = 1;
        }
        movement.Normalize();
        return movement;    
    }
}
