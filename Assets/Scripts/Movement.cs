using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private float rotationY = 0;
    private CharacterController characterController;

    private bool canMove = true;
    
    public InputActionReference lookAction;
    public InputActionReference runAction;
    public InputActionReference moveAction;
    public InputActionReference jumpAction;
    public InputActionReference crouchAction;
	public InputActionReference grabAction;
	public InputActionReference petAction;
    public InputActionReference specialAction;

    public InputActionReference[] numKeys = new InputActionReference[10];

    public InputActionReference debugKey;

    public Transform pickUpSpot;
    
    private BunnyAI heldBunny;
    private bool menuOpen = false;
    private int menuType = -1;

    public GameObject foodInHand;
    public GameObject foodPrefab;

    private float lastFoodVal = 1f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        EventHandler.OnMenuOpened += MenuChange;
    }

    private void MenuChange(bool open, int type)
    {
        menuOpen = open;
        menuType = type;
    }

    public void DiscardBunny()
    {
        heldBunny.gameObject.SetActive(false);
        heldBunny = null;
    }

    public void ReceiveBunny(BunnyAI bnuy)
    {
        heldBunny = bnuy;
        heldBunny.gameObject.SetActive(true);
    }

    void Update()
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        bool isRunning = runAction.action.IsPressed();
        Vector2 movement = moveAction.action.ReadValue<Vector2>();
        float curSpeedX = canMove ? (isRunning ? runSpeed : walkSpeed) * movement.y : 0;
        float curSpeedY = canMove ? (isRunning ? runSpeed : walkSpeed) * movement.x : 0;
        float movementDirectionY = moveDirection.y;

        playerCamera.transform.localPosition = Vector3.zero;

        moveDirection = (forward * curSpeedX) + (right * curSpeedY);


        if (jumpAction.action.WasPressedThisFrame() && canMove && characterController.isGrounded && (!menuOpen || menuType != 0))
        {
            moveDirection.y = jumpPower;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }


        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        if (menuOpen && menuType == 0)
        {
            characterController.Move(new Vector3(0, moveDirection.y, 0) * Time.deltaTime);
            return;
        }

        if (crouchAction.action.IsPressed() && canMove)
        {
            characterController.height = crouchHeight;
            walkSpeed = crouchSpeed;
            runSpeed = crouchSpeed;
        }
        else
        {
            characterController.height = defaultHeight;
            walkSpeed = 6f;
            runSpeed = 12f;
        }

        characterController.Move(moveDirection * Time.deltaTime);

        if (canMove)
        {
            Vector2 look = lookAction.action.ReadValue<Vector2>();
            rotationX += -look.y * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, look.x * lookSpeed, 0);
        }

        bool isHit =
            Physics.Raycast(playerCamera.transform.position, playerCamera.transform.TransformDirection(Vector3.forward),
                out RaycastHit hit, 3);
        bool bunnyBefore = isHit && hit.transform.CompareTag("Bunny");
        bool itemBefore = isHit && hit.transform.CompareTag("Item");
        bool buildingBefore = isHit && hit.transform.CompareTag("Building");

        EventHandler.NotifyGrabAction((bunnyBefore && !heldBunny) || itemBefore, buildingBefore ? 1 : 0);

        if (petAction.action.WasPressedThisFrame() && (!menuOpen || menuType != 1))
        {
            if (heldBunny)
            {
                if (buildingBefore)
                {
                    EventHandler.SendBuildingClick(heldBunny, 0, hit.transform.GetComponentInParent<BuildingScript>().guid);
                }
                else
                {
                    heldBunny.gameObject.GetComponent<BunnyAI>().Pet();
                }
            }
            else if (bunnyBefore)
            {
                hit.transform.gameObject.GetComponent<BunnyAI>().Pet();
                return;
            }
            else if (buildingBefore)
            {
                EventHandler.SendBuildingClick(null, 0, hit.transform.GetComponentInParent<BuildingScript>().guid);
            }
        }

		if(grabAction.action.WasPressedThisFrame() && (!menuOpen || menuType != 1))
        {
            bool thisRun = false;
            if (bunnyBefore)
            {
                //Pick up bunny
                if (!heldBunny)
                {
                    hit.transform.parent = pickUpSpot;
                    hit.transform.position = pickUpSpot.position;
                    hit.transform.rotation = pickUpSpot.rotation;

                    heldBunny = hit.transform.GetComponent<BunnyAI>();
                    heldBunny.StopEverything();
                    EventHandler.ChangeBunnyHoldStatus(heldBunny.bunnyData);
                    thisRun = true;
                }
            }
            
            if (heldBunny && !thisRun) //drop bunny
            {
                if (buildingBefore)
                {
                    EventHandler.SendBuildingClick(heldBunny, 1, hit.transform.GetComponentInParent<BuildingScript>().guid);
                    return;
                }
                else
                {
                    heldBunny.transform.parent = null;
                    heldBunny.StartEverything();
                    EventHandler.ChangeBunnyHoldStatus(null);
                    heldBunny = null;
                    return;
                }
            }

            if (buildingBefore)
            {
                EventHandler.SendBuildingClick(null, 1, hit.transform.GetComponentInParent<BuildingScript>().guid);
                return;
            }
            
            if (itemBefore && !thisRun) //pick up item
            {
                var script = hit.transform.GetComponent<FoodScript>();
                lastFoodVal = script.foodValue;
                script.PickUpDestroy();
                IncrementFood();
            }
            else if (foodInHand.activeSelf && !thisRun) //drop item
            {
                DecrementFood();

                Vector3 pos = transform.position + playerCamera.transform.TransformDirection(Vector3.forward);
                pos.y = playerCamera.transform.position.y;
                Instantiate(foodPrefab, pos, Quaternion.identity);
            }
        }

        if (specialAction.action.WasPressedThisFrame() && foodInHand.activeSelf && heldBunny)
        {
            DecrementFood();
            heldBunny.EatFood(lastFoodVal);
        }

        for (var index = 0; index < numKeys.Length; index++)
        {
            var key = numKeys[index];
            if (key.action.IsPressed())
            {
                EventHandler.NotifyNumberPress(index);
            }
        }

        if (debugKey.action.WasPressedThisFrame()) //TODO: DEBUG ONLY, REMOVE LATER
        {
            IncrementFood();
        }
    }

    void IncrementFood()
    {
        Inventory.foodAmount++;
        if (Inventory.foodAmount != 0)
        {
            foodInHand.SetActive(true);
        }
    }

    void DecrementFood()
    {
        Inventory.foodAmount--;
        if (Inventory.foodAmount == 0)
        {
            foodInHand.SetActive(false);
        }
    }
}