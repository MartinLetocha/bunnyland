using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public enum Mood
{
    Happy,
    Angry,
    Hungry,
    Thirsty
}
public class BunnyAI : MonoBehaviour
{
    [SerializeField]
    private Vector3 spawnPosition;
    public float roamRadius = 5;
    private Rigidbody rb;
    public float moveSpeed = 2;
    private bool positionReached = false;
    private Animator animator;
    private bool stopSliding = true;
    private int jumpsLeft = 0;
    public int maxJumps = 5;
    public float timeToRotate = 1;
    private bool rotating = false;
    public float jumpForce = 5;

    private bool block = false;

    public Transform nameCanvas;
    public BunnyData bunnyData;
    private Transform player;
    
    private bool setSpawnOnRelease = false;
    
    public ParticleSystem particleSystem;
    public Material particleMaterial;
    public Texture happyParticle;
    public Texture sadParticle;
    public Texture hungryParticle;
    public Texture thirstyParticle;

    private float petTime = 0f;
    private float petAnimLength = 0f;
    private bool waitingPet = false;
    public Animator subAnim;
    public AnimationClip petAnim;
    private float petHappyCooldownTime = 9999f;
    private float petHappyCooldownThreshold = 30f;
    private float petHappyBonus = 5f;
    
    private float statusTime = 0f;
    private float statusThreshold = 60;
    private float statusLoss = 1;
    private int statusCycle = 0;

    private bool jumpingAtFood = false;
    private Vector3 foodLocation = Vector3.positiveInfinity;
    private FoodScript foodScript;

    void Awake()
    {
        EventHandler.OnFoodLocation += OnFoodLocation;
        EventHandler.OnNotifyFoodDeath += OnNotifyFoodDeath;
        subAnim.keepAnimatorStateOnDisable = true;
        animator.keepAnimatorStateOnDisable = true;
    }

    private void OnDestroy()
    {
        EventHandler.OnFoodLocation -= OnFoodLocation;
        EventHandler.OnNotifyFoodDeath -= OnNotifyFoodDeath;
    }

    private void OnNotifyFoodDeath(string id)
    {
        if (foodScript && id == foodScript.id.ToString())
        {
            ClearFoodTarget();
        }
    }

    private void ClearFoodTarget()
    {
        jumpingAtFood = false;
        foodLocation = Vector3.positiveInfinity;
        foodScript = null;
    }

    void Start()
    {
        spawnPosition = gameObject.transform.position;
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public void EatFood(float value)
    {
        bunnyData.Saturation += value;
        PlayParticles(Mood.Hungry);
    }

    private void OnFoodLocation(Vector3 location, FoodScript script)
    {
        if (!script || !script.CanBeEaten)
            return;

        if (!jumpingAtFood || !foodScript || !foodScript.CanBeEaten ||
            Vector3.Distance(transform.position, location) < Vector3.Distance(transform.position, foodScript.transform.position))
        {
            foodLocation = location;
            foodScript = script;
            jumpingAtFood = true;
        }
    }

    void Update()
    {
        nameCanvas.rotation = Quaternion.LookRotation(transform.position - player.position);
        
        petHappyCooldownTime += Time.deltaTime;
        statusTime += Time.deltaTime;

        if (statusTime >= statusThreshold)
        {
            statusTime = 0;
            if (bunnyData.Saturation < 50 || bunnyData.Hydration < 50)
            {
                bunnyData.Happiness -= statusLoss;
            }
            bunnyData.Saturation -= statusLoss;
            bunnyData.Hydration -= statusLoss;

            bool played = false;
            if (bunnyData.Happiness < 25 && statusCycle == 0)
            {
                PlayParticles(Mood.Angry);
                statusCycle++;
                played = true;
            }
            if (bunnyData.Hydration < 50 && !played && statusCycle < 2)
            {
                PlayParticles(Mood.Thirsty);
                if (statusCycle == 0)
                    statusCycle = 1;
                statusCycle++;
                played = true;
            }
            if (bunnyData.Saturation < 50 && !played)
            {
                PlayParticles(Mood.Hungry);
                statusCycle = 0;
            }
        }

        if (waitingPet)
        {
            petTime += Time.deltaTime;
            if (petTime >= petAnimLength)
            {
                PlayParticles(Mood.Happy);
                petTime = 0;
                waitingPet = false;
            }
        }
        
        if (block)
            return;

        if (jumpingAtFood)
        {
            if (!foodScript || !foodScript.CanBeEaten)
            {
                ClearFoodTarget();
            }
            else
            {
                foodLocation = foodScript.transform.position;
                if (Vector3.Distance(transform.position, foodLocation) < foodScript.foodRadius)
                {
                    foodScript.Eat(this);
                    jumpingAtFood = false;
                }
            }
        }
        
        if (jumpsLeft <= 0 && !rotating)
        {
            rotating = true;
            Vector3 target = spawnPosition;
            var distanceFromSpawn = Vector3.Distance(spawnPosition, transform.position);
            if (distanceFromSpawn < roamRadius)
            {
                target = new Vector3(spawnPosition.x + roamRadius * Mathf.Cos(Mathf.Deg2Rad * Random.Range(0, 360)), 0,
                    spawnPosition.z + roamRadius * Mathf.Sin(Mathf.Deg2Rad * Random.Range(0, 360)));
            }

            if (jumpingAtFood)
            {
                target = foodLocation;
            }
            jumpsLeft = Random.Range(1, maxJumps);
            transform.DOLookAt(target, timeToRotate).OnComplete(RotationComplete);
        }


        if (!positionReached && !rotating && jumpsLeft > 0)
        {
            positionReached = true;
            JumpAnimation();
        }
    }

    public void Pet()
    {
        subAnim.SetTrigger("Pet");
        petAnimLength = petAnim.length / 2f;
        waitingPet = true;
        if (petHappyCooldownTime >= petHappyCooldownThreshold)
        {
            petHappyCooldownTime = 0f;
            float tempHappy = petHappyBonus;
            if (bunnyData.Saturation < 50)
            {
                tempHappy /= 3;
            }
            if (bunnyData.Hydration < 50)
            {
                tempHappy /= 3;
            }
            bunnyData.Happiness += tempHappy;
        }
    }

    public void StopEverything()
    {
        animator.Play("Held");
        rb.useGravity = false;
        rb.freezeRotation = true;
        rb.isKinematic = true;
        block = true;
        transform.DOPause();
    }

    public void StartEverything()
    {
        rb.useGravity = true;
        rb.freezeRotation = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationZ;
        rb.isKinematic = false;
        block = false;
        transform.DOPlay();
        positionReached = false;
        rotating = false;
        jumpsLeft = 1;
        animator.SetTrigger("StopHold");
        if (setSpawnOnRelease)
        {
            spawnPosition = gameObject.transform.position;
        }
    }

    private void OnCollisionStay(Collision other)
    {
        if (other.collider.CompareTag("Ground") && stopSliding)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }

    private void JumpAnimation()
    {
        if (bunnyData.Name == "Leon")
        {
            animator.SetTrigger("SpecialJump");
        }
        else if (Random.Range(0, 100) == 0)
        {
            animator.SetTrigger("SpecialJump");
        }
        else
        {
            animator.SetTrigger("Jump");
        }
    }

    public void Jump()
    {
        stopSliding = false;
        var direction = transform.rotation * Vector3.forward * moveSpeed;
        rb.AddForce(new Vector3(direction.x, jumpForce, direction.z), ForceMode.Impulse);
    }

    public void ChangeSpawnOnRelease()
    {
        setSpawnOnRelease = !setSpawnOnRelease;
    }
    void RotationComplete()
    {
        rotating = false;
    }
    void PositionReached()
    {
        jumpsLeft--;
        stopSliding = true;
        positionReached = false;
    }

    public void PlayParticles(Mood mood)
    {
        ChangeParticle(mood);
        particleSystem.Play();
    }

    void ChangeParticle(Mood mood)
    {
        switch (mood)
        {
            case Mood.Happy:
                particleMaterial.SetTexture("_BaseMap", happyParticle);
                particleMaterial.color = Color.paleVioletRed;
                break;
            case Mood.Angry:
                particleMaterial.SetTexture("_BaseMap", sadParticle);
                particleMaterial.color = Color.red;
                break;
            case Mood.Hungry:
                particleMaterial.SetTexture("_BaseMap", hungryParticle);
                particleMaterial.color = Color.saddleBrown;
                break;
            case Mood.Thirsty:
                particleMaterial.SetTexture("_BaseMap", thirstyParticle);
                particleMaterial.color = Color.dodgerBlue;
                break;
        }
    }
}
