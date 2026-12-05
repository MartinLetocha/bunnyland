using System;
using UnityEngine;

public static class EventHandler
{
    public delegate void BunnyChange(BunnyData bunnyData);
    public delegate void BunnySend(BunnyAI bunnyData, int type, Guid id);
    public static event BunnyChange OnBunnyHoldChange;
    public static event BunnySend OnBunnyBuildingSend;

    public delegate void MenuOpened(bool open);
    public delegate void MenuOpenedExtra(bool open, int type);
    public static event MenuOpenedExtra OnMenuOpened;
    public static event MenuOpenedExtra OnGrabAction;

    public delegate void Location(Vector3 location, FoodScript script);
    public static event Location OnFoodLocation;

    public delegate void NotifyString(string id);
    public static event NotifyString OnNotifyFoodDeath;

    public delegate void NotifyInt(int id);
    public static event NotifyInt OnNotifyNumberPress;
    
    public static void ChangeBunnyHoldStatus(BunnyData bunnyData)
    {
        OnBunnyHoldChange?.Invoke(bunnyData);
    }

    public static void SendBuildingClick(BunnyAI bunnyAI, int type, Guid id)
    {
        OnBunnyBuildingSend?.Invoke(bunnyAI, type, id);
    }

    public static void ChangeMenuOpened(bool open, int type)
    {
        OnMenuOpened?.Invoke(open, type);
    }

    public static void TransmitFoodLocation(Vector3 location, FoodScript script)
    {
        OnFoodLocation?.Invoke(location, script);
    }

    public static void NotifyFoodDeath(string id)
    {
        OnNotifyFoodDeath?.Invoke(id);
    }

    public static void NotifyGrabAction(bool isGrabbable, int type)
    {
        OnGrabAction?.Invoke(isGrabbable, type);
    }

    public static void NotifyNumberPress(int number)
    {
        OnNotifyNumberPress?.Invoke(number);
    }
}
