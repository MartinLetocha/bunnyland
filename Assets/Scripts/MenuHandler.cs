using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuHandler : MonoBehaviour
{
    private BunnyData bunnyData = null;
    public InputActionReference pauseAction;
    public InputActionReference bunnyMenuAction;
    public InputActionReference buildMenuAction;
    public CanvasGroup pauseGroup;
    public CanvasGroup bunnyGroup;
    public CanvasGroup cursorGroup;
    public CanvasGroup buildGroup;

    public TMP_InputField bunnyNameField;
    
    private bool menuOpen = false;
    public BunnyData BunnyData;
    
    public Slider happinessSlider;
    public Slider saturationSlider;
    public Slider hydrationSlider;
    
    public TMP_Text happinessSliderText;
    public TMP_Text saturationSliderText;
    public TMP_Text hydrationSliderText;
    
    public Image cursor;
	public Sprite blankCursor;
	public Sprite grabCursor;
	public Sprite interactCursor;
    
    public TMP_Text foodCountText;
    
    public CanvasGroup[] buildingUIs = new CanvasGroup[10]; //types in enum repository

    private int currentMenuType = 0;
    private int specialPause = 0;
    void Start()
    {
        EventHandler.OnBunnyHoldChange += OnBunnyHoldChange;
        EventHandler.OnGrabAction += OnGrabAction;
        EventHandler.OnNotifyNumberPress += OnNotifyNumberPress;
    }
    
    private void OnDestroy()
    {
        EventHandler.OnBunnyHoldChange -= OnBunnyHoldChange;
        EventHandler.OnGrabAction -= OnGrabAction;
        EventHandler.OnNotifyNumberPress -= OnNotifyNumberPress;
    }
    
    private void OnNotifyNumberPress(int id)
    {
        //TODO: adjust UI to show active building
    }

    private void OnGrabAction(bool isGrabbable, int type)
    {
        if (type == 1)
        {
            cursor.sprite = interactCursor;
        }
        else if (isGrabbable)
        {
            cursor.sprite = grabCursor;
        }
        else
        {
            cursor.sprite = blankCursor;
        }
    }

    private void OnBunnyHoldChange(BunnyData bunnyData)
    {
        this.bunnyData = bunnyData;
        if (!bunnyData)
            return;
        happinessSlider.value = bunnyData.Happiness;
        saturationSlider.value = bunnyData.Saturation;
        hydrationSlider.value = bunnyData.Hydration;
        BunnyData.ApplyChanges(bunnyData);
    }

    public void ChangeName()
    {
        if (bunnyData)
        {
            bunnyData.Name = bunnyNameField.text;
        }
    }
    
    void Update()
    {
        if (bunnyData)
        {
            happinessSlider.value = bunnyData.Happiness;
            happinessSliderText.text = $"{bunnyData.Happiness:#.#}/100";
            saturationSlider.value = bunnyData.Saturation;
            saturationSliderText.text = $"{bunnyData.Saturation:#.#}/100";
            hydrationSlider.value = bunnyData.Hydration;
            hydrationSliderText.text = $"{bunnyData.Hydration:#.#}/100";
        }

        foodCountText.text = Inventory.foodAmount.ToString();

        if (pauseAction.action.WasPressedThisFrame())
        {
            if (pauseGroup.alpha == 0)
            {
                if (menuOpen)
                    specialPause = currentMenuType;
                pauseGroup.alpha = 1;
                pauseGroup.blocksRaycasts = true;
                pauseGroup.interactable = true;
                Time.timeScale = 0;
                HandleCursor(true, 0);
            }
            else if (pauseGroup.alpha == 1)
            {
                pauseGroup.alpha = 0;
                pauseGroup.blocksRaycasts = false;
                pauseGroup.interactable = false;
                Time.timeScale = 1;
                if (specialPause == -1)
                {
                    HandleCursor(false, 0);
                }
                else
                {
                    HandleCursor(true, specialPause);
                    menuOpen = true;
                    specialPause = -1;
                }
            }
        }

        if (buildMenuAction.action.WasPressedThisFrame())
        {
            if (buildGroup.alpha == 0 && !menuOpen)
            {
                currentMenuType = 1;
                HandleCursor(true, 1);
                buildGroup.alpha = 1;
            }
            else if (buildGroup.alpha == 1 && menuOpen)
            {
                HandleCursor(false, 1);
                currentMenuType = -1;
                buildGroup.alpha = 0;
            }
        }

        if (bunnyData && bunnyMenuAction.action.WasPressedThisFrame() && EventSystem.current.currentSelectedGameObject != bunnyNameField.gameObject)
        {
            if (bunnyGroup.alpha == 0 && !menuOpen)
            {
                currentMenuType = 0;
                bunnyGroup.alpha = 1;
                bunnyGroup.blocksRaycasts = true;
                bunnyGroup.interactable = true;
                HandleCursor(true, 0);
                bunnyNameField.text = bunnyData.Name;
            }
            else if (bunnyGroup.alpha == 1 && menuOpen)
            {
                currentMenuType = -1;
                EventSystem.current.SetSelectedGameObject(null);
                bunnyGroup.alpha = 0;
                bunnyGroup.blocksRaycasts = false;
                bunnyGroup.interactable = false;
                HandleCursor(false, 0);
            }
        }
    }

    public void ChangeSpawnOnRelease()
    {
        bunnyData.bunnyAI.ChangeSpawnOnRelease();
    }

    void HandleCursor(bool on, int type)
    {
        menuOpen = on;
        EventHandler.ChangeMenuOpened(on, type);
        if (type == 1)
        {
            on = false;
        }
        Cursor.lockState = on ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = on;
        cursorGroup.alpha = on ? 0 : 1;
    }
}
