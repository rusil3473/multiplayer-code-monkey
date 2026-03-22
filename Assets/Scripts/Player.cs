using System;
using TMPro.EditorUtilities;
using UnityEngine;

public class Player : MonoBehaviour
{
   
    public static Player Instance { get; private set; }

    public event EventHandler<OnSelectedCounterChangeEventArgs> OnSelectedCounterChange;
    public class OnSelectedCounterChangeEventArgs : EventArgs { public ClearCounter selectedCounter; }


    [SerializeField]
    float speed = 7f;
    [SerializeField]
    private LayerMask countersLayerMask;

    [SerializeField]
    private GameInput gameInput;
    private Vector3 moveDir;

    private Vector3 lastInteractDir;
    private ClearCounter selectedCounter;

    private bool isWalking = false;

    private void Awake()
    {
        if(Instance==null)Instance = this;
        else Destroy(gameObject);
    }
    private void Start()
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction;
    }

    private void GameInput_OnInteractAction(object sender, System.EventArgs e)
    {
        if (selectedCounter != null) selectedCounter.Interact();
    }

    private void Update()
    {
        HandleMovement();
        HandleInteractions();
    }

    private void HandleInteractions() {

        if (moveDir != Vector3.zero) { 
            lastInteractDir = moveDir;
        }
   
        const float interactionDistance = 2f;
        if (Physics.Raycast(transform.position, lastInteractDir, out RaycastHit hitInfo, interactionDistance, countersLayerMask))
        {
            if (hitInfo.transform.TryGetComponent(out ClearCounter clearCounter))
            {
                if (selectedCounter != clearCounter)
                {
                    SetSelectedCounter(clearCounter);
                }
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else {
            SetSelectedCounter(null);
        }
        
        
    }

    public bool IsWalking()
    {
        return isWalking;
    }

    private void HandleMovement() {
        Vector2 movement = gameInput.GetMovementVectorNomalized();
        moveDir = new Vector3(movement.x, 0, movement.y);
        float moveDistance = speed * Time.deltaTime;

        const float playerRadius = 0.7f;
        const float playerHeight = 2f;
        Vector3 moveDirX = new Vector3(moveDir.x, 0, 0);
        Vector3 moveDirZ = new Vector3(0, 0, moveDir.z);
         
        bool canMoveX = !Physics.CapsuleCast(transform.position, transform.position + transform.up * playerHeight, playerRadius, moveDirX, moveDistance);
        bool canMoveZ = !Physics.CapsuleCast(transform.position, transform.position + transform.up * playerHeight, playerRadius, moveDirZ, moveDistance);

        if (canMoveX && canMoveZ) transform.position += moveDistance * moveDir;
        else if (canMoveX) transform.position += moveDistance * moveDirX.normalized;
        else if (canMoveZ) transform.position += moveDistance * moveDirZ.normalized;



        float rotationSpeed = 10f;
        isWalking = moveDir != Vector3.zero;


        transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotationSpeed);
    }

    private void SetSelectedCounter(ClearCounter selectedCounter) {
        this.selectedCounter = selectedCounter;


        OnSelectedCounterChange?.Invoke(this, new OnSelectedCounterChangeEventArgs
        {
            selectedCounter = selectedCounter
        });
    }
}
