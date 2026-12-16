using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private GameObject camera;

    [SerializeField] private InputActionAsset playerControls;

    private InputAction walkAction;
    private InputAction rotateAction;

    private Vector2 moveAmount;
    private Vector2 rotateAmount;

    [SerializeField] private Rigidbody rb;

    [Header("Speed Amount")]
    [SerializeField] private float walkSpeed;
    [SerializeField] private float rotateSpeed;

    private bool activateMovement;

    [Header("Interact")]
    [SerializeField] GameObject interactableObject;
    [SerializeField] bool canInteract = false;
    [SerializeField] InputAction interactAction;
   
    [SerializeField] GameObject SnapPoint;
    [SerializeField] private GameObject PickedUpItem;

    [Header("NPC Status")]
    [SerializeField] private NPCSeatAssigner npcInRange;
    [SerializeField] private Seat seatInRange;

    // De Grab waarvan het keuzemenu nu open staat
    private Grab activeGrab;

    enum PickUpState
    {
        none,
        CanPlace,
        CanPickUp
    }
    PickUpState pickupstate = PickUpState.none;
    [SerializeField] bool PickedUp = false;
    [SerializeField] Bord WhereToPlace;
    



    //private void OnEnable()
    //{
    //    playerControls.FindActionMap("Xbox Controller").Enable();
    //}

    [SerializeField] private InputActionReference InteractButton;


    private void OnEnable()
    {
        InteractButton.action.Enable();
        InteractButton.action.performed += Interact;
    }
    private void OnDisable()
    {
        // Unsubscribe, otherwise pressing A after leaving the scene calls Interact on a destroyed player
        InteractButton.action.performed -= Interact;
    }

    private void Awake()
    {
        walkAction = playerControls.FindAction("Walking");
        rotateAction = playerControls.FindAction("Rotating");
        interactAction = playerControls.FindAction("Interact");

        rb = GetComponent<Rigidbody>();

        camera = Camera.main.gameObject;
    }


    private void Update()
    {
        if (PauseMenuController.IsPaused)
        {
            moveAmount = Vector2.zero;
            rotateAmount = Vector2.zero;
            return;
        }

        moveAmount = walkAction.ReadValue<Vector2>();
        rotateAmount = rotateAction.ReadValue<Vector2>();

        //InteractInput();
    }

    private void FixedUpdate()
    {
        Movement();
    }

    public void ActivateMovement(InputAction.CallbackContext context)
    {
        if (!activateMovement)
        {
            activateMovement = true;
        }
    }

    private void Movement()
    {
       if (moveAmount != Vector2.zero)
        {
            Vector3 camRight = camera.transform.right;
            camRight.y = 0;
            camRight.Normalize();

            Vector3 camForward = camera.transform.forward;
            camForward.y = 0;
            camForward.Normalize();

            Vector3 moveDir = (camForward * moveAmount.y + camRight * moveAmount.x) * walkSpeed;

            rb.linearVelocity = new Vector3(moveDir.x, rb.linearVelocity.y, moveDir.z);
            transform.forward = new Vector3(moveDir.x, 0, moveDir.z);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, 0, 0);
            rb.angularVelocity = new Vector3(0, 0, 0);
            activateMovement = false;
        }
    }

    //Detect if the player is in range of an interactable object and set the canInteract variable to true.
    private void OnTriggerStay(Collider other)
    {
        //Placeable place
        if(other.gameObject.TryGetComponent<Placeable>(out var placeable))
        {
            WhereToPlace = other.gameObject.GetComponent<Bord>();
            if(WhereToPlace.HoldingSomething == false || WhereToPlace.HoldingSomething == true && other.gameObject == General_Game_Manager.Instance.Board && PickedUpItem != null)
            {
                pickupstate = PickUpState.CanPlace;
            }
            else
            {
                pickupstate = PickUpState.CanPickUp;
            }
        }

        //Ingredient Table
        else if (other.gameObject.TryGetComponent<Interactable>(out var interactable))
        {
            interactableObject = other.gameObject;
            canInteract = true;
        }

        //Interact with Npc
        if (other.CompareTag("NPC"))
        {
            npcInRange = other.GetComponentInParent<NPCSeatAssigner>();
        }

        //Interact with Seat
        Seat seat = other.GetComponentInParent<Seat>();
        if (seat != null)
        {
            seatInRange = seat;
        }
    }

    //Detect if the player is out of range of an interactable object and set the canInteract variable to false.
    private void OnTriggerExit(Collider other)
    {
        //Interactable objects out of reach
        if(canInteract && other.gameObject == interactableObject)
        {
            canInteract = false;
            interactableObject = null;
            Debug.Log("Exited");
        }
        WhereToPlace = null;
        pickupstate = PickUpState.none;

        //Npc out of reach
        if (other.CompareTag("NPC"))
        {
            npcInRange = null;
        }

        //Seat out of Reach
        Seat seat = other.GetComponentInParent<Seat>();
        if (seat != null && seat == seatInRange)
        {
            seatInRange = null;
        }
    }

    //Interact with the object if A is pressed and the player is in range of the object.
    private void Interact(InputAction.CallbackContext context)
    {
        if (PauseMenuController.IsPaused) return;   // A is also "confirm" in the menu

        Debug.Log("Interact pressed");
        if (PickedUp && PickedUpItem != null && npcInRange != null)
        {
            Customer_Behaviour customer = npcInRange.GetComponent<Customer_Behaviour>();
            if (customer != null && customer.WaitingForFood)
            {
                DeliverFood(customer);
                return;
            }
        }

        if (pickupstate == PickUpState.CanPickUp && WhereToPlace.HoldingSomething == true && PickedUpItem == null)
        {
            PickUp();
        }
        if (PickedUp && pickupstate == PickUpState.CanPlace)
        {
            Place();
        }
        else if (canInteract && interactableObject != null && !PickedUp)
        {
            GrabObject();
            Debug.Log("work?");
        }

        if (npcInRange != null)
        {
            npcInRange.AssignRandomSeat();
        }

        if (seatInRange != null)
        {
        if (seatInRange.IsDirty)
        {
            if (!PickedUp) seatInRange.Clean();
        }
        else
        {
            seatInRange.ConfirmSeat();
        }
        }
    }

    private void DeliverFood(Customer_Behaviour customer)
{
    Food_Holder_List holder = PickedUpItem.GetComponentInChildren<Food_Holder_List>();

    if (holder == null)
    {
        Debug.LogWarning("No Food_Holder_List found on " + PickedUpItem.name, PickedUpItem);
        return;
    }

    customer.Receive_Food(holder);

    Destroy(PickedUpItem);
    PickedUpItem = null;
    PickedUp = false;
}

    private void PickUp()
    {
        WhereToPlace.RemoveIngredients(SnapPoint);
        PickedUp = true;
        PickedUpItem = WhereToPlace.HoldingObject;
        WhereToPlace.HoldingObject = null;

    }
    private void Place()
    {
        if (PickedUp)
        {
            WhereToPlace.AcceptPlaceDown(PickedUpItem);
            WhereToPlace.AddIngredient();

            PickedUp = false;
            PickedUpItem = null;
            pickupstate = PickUpState.CanPickUp;
        }
    }
    

    private void GrabObject()
    {
        GameObject food = interactableObject.GetComponent<Interactable>().IE_Interact();

        // Geen food terug = er staat een keuzemenu open, wacht op de knop
        if (food == null)
        {
            if (interactableObject.TryGetComponent<Grab>(out var grab))
            {
                if (activeGrab != null) activeGrab.OnIngredientChosen -= SpawnFood;
                activeGrab = grab;
                grab.ChooseIngredient(0);
                activeGrab.OnIngredientChosen += SpawnFood;
            }
            return;
        }

        SpawnFood(food);
    }

    private void SpawnFood(GameObject food)
    {
        if (activeGrab != null)
        {
            activeGrab.OnIngredientChosen -= SpawnFood;
            activeGrab = null;
        }

        GameObject foodInstance = Instantiate(food, SnapPoint.transform.position, SnapPoint.transform.rotation);
        foodInstance.transform.parent = SnapPoint.transform;
        foodInstance.transform.localPosition = Vector3.zero;

        PickedUp = true;

        canInteract = false;
        PickedUpItem = foodInstance;
        interactableObject = null;
    }



}


