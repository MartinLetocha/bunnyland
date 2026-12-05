using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class FoodScript : MonoBehaviour
{
    public Guid id;
    private bool held = false;
    public float foodRadius = 5f;
    public float foodValue = 5f;
    public float foodFlyTime = 1f;
    private bool markedForDeath = false;
    public bool beingEaten = false;
    public BoxCollider foodCollider;
    public Rigidbody foodRigidbody;
    public bool CanBeEaten => isActiveAndEnabled && !held && !beingEaten && !markedForDeath;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        id = Guid.NewGuid();
        EventHandler.OnNotifyFoodDeath += OnNotifyFoodDeath;
        StartCoroutine(WaitForCall());
    }
    
    private void OnDestroy()
    {
        EventHandler.OnNotifyFoodDeath -= OnNotifyFoodDeath;
        transform.DOKill();
    }

    IEnumerator WaitForCall()
    {
        yield return new WaitForSeconds(1);
        AnnounceLocation();
    }

    private void OnNotifyFoodDeath(string id)
    {
        if (CanBeEaten)
        {
            StartCoroutine(AnnounceNextFrame());
        }
    }

    private IEnumerator AnnounceNextFrame()
    {
        yield return null;
        AnnounceLocation();
    }

    private void AnnounceLocation()
    {
        if (CanBeEaten)
            EventHandler.TransmitFoodLocation(transform.position, this);
    }

    public void PickUpDestroy()
    {
        try
        {
            EventHandler.NotifyFoodDeath(id.ToString());
        }
        finally
        {
            Destroy(gameObject);
        }
    }

    public void Eat(BunnyAI ai)
    {
        if (!CanBeEaten || !ai)
            return;

        beingEaten = true;
        foodCollider.enabled = false;
        foodRigidbody.isKinematic = true;
        Vector3 startPosition = transform.position;
        DOVirtual.Float(0f, 1f, foodFlyTime, progress =>
        {
            if (ai)
                transform.position = Vector3.Lerp(startPosition, ai.transform.position, progress);
        }).SetTarget(transform).OnComplete(() => DestroyFood(ai));
    }

    private void DestroyFood(BunnyAI ai)
    {
        markedForDeath = true;
        try
        {
            if (ai)
                ai.EatFood(foodValue);
        }
        finally
        {
            try
            {
                EventHandler.NotifyFoodDeath(id.ToString());
            }
            finally
            {
                // An exception in a listener must not leave an uneatable food object behind.
                Destroy(gameObject);
            }
        }
    }
}
