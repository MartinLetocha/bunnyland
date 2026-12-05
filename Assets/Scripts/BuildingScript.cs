using System;
using UnityEngine;

public class BuildingScript : MonoBehaviour
{
    public BuildingType buildingType = BuildingType.None;
    [SerializeField]
    private BunnyAI[] bunnyStorage = new BunnyAI[5];
    private MenuHandler menuHandler;
    private BunnySpawner bunnySpawner;
    public Guid guid = Guid.NewGuid();

    void Start()
    {
        EventHandler.OnBunnyBuildingSend += OnBunnyBuildingSend;
        menuHandler = GameObject.Find("MenuHandler").GetComponent<MenuHandler>();
        bunnySpawner = GameObject.Find("BunnySpawner").GetComponent<BunnySpawner>();
    }

    void OnDestroy()
    {
        EventHandler.OnBunnyBuildingSend -= OnBunnyBuildingSend;
    }

    private void Interact() //opens the building's menu
    {
    }

    private void Deposit(BunnyAI bunny) //puts a bunny inside the building
    {
        switch (buildingType)
        {
            case BuildingType.Hole:
                if (bunnyStorage[1])
                    return;
                if (bunnyStorage[0])
                {
                    bunnyStorage[1] = bunny;
                    bunnySpawner.RemoveBunnyFromPlayer();
                    return;
                }

                bunnyStorage[0] = bunny;
                bunnySpawner.RemoveBunnyFromPlayer();
                break;
        }
    }

    private void Take() //takes a bunny from the building
    {
        switch (buildingType)
        {
            case BuildingType.Hole:
                if (!bunnyStorage[0] && !bunnyStorage[1])
                    return;
                bunnySpawner.GiveBunnyToPlayer(bunnyStorage[0]);
                if (bunnyStorage[1])
                {
                    bunnyStorage[0] = bunnyStorage[1];
                    bunnyStorage[1] = null; //TODO: bunny is paused when taken out
                }
                break;
        }
    }

    private void OnBunnyBuildingSend(BunnyAI bunnyAI, int type, Guid id) //0=left click, 1 = e
    {
        if (id != guid)
            return;
        if (bunnyAI)
        {
            if (type == 1)
            {
                Deposit(bunnyAI);
                return;
            }

            Interact();
        }
        else
        {
            if (type == 1)
            {
                Take();
                return;
            }

            Interact();
        }
        //show UI according to building type, type here is 0 for interact so normal and 1 to deposit a bunny if bunnyAI, bunnyAI and 0 is just normal open
    }
}