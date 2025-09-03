using UnityEngine;
using System.Collections;
using Pathfinding;

public class Player : MonoBehaviour
{
    [Header("Raycast Stuff")]
    [SerializeField] private LayerMask customerLayer;

    private Customer myCustomerScript;

    private AIPath ai;
    private Camera mainCamera;
    private Animator myAnimator;
    private SpriteRenderer mySpriteRenderer;


    [Header("Player Private Variables")]
    [SerializeField] private float maxSpeed = 10f;

    private bool isRunning;

    private void Awake()
    {
        myCustomerScript = FindAnyObjectByType<Customer>();

        ai = GetComponent<AIPath>();
        mainCamera = Camera.main;
        myAnimator = GetComponent<Animator>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        ai.maxSpeed = maxSpeed;
    }

    void Update()
    {
        FollowMousePosition(maxSpeed);
        AnimationsForPlayer();
        WhichWayIsthePlayerLooking();
    }

    //Bring player to mouse position when mouse0 is Clicked on the right layer
    private void FollowMousePosition(float maxSpeed)
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Vector2 world = mainCamera.ScreenToWorldPoint(Input.mousePosition);

            var hit = Physics2D.OverlapPoint(world, customerLayer);
            if (hit == null) return;

            isRunning = true;
            ai.destination = hit.transform.position;
            ai.SearchPath();
        }
        else if (ai.reachedEndOfPath)
        {
            isRunning = false;
        }
    }


    //player interracts with current customer
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Customer")
        {
            if (myCustomerScript.wantsProduct)
            {
                myCustomerScript.product = myCustomerScript.products[Random.Range(0, myCustomerScript.products.Length)];
                Debug.Log(myCustomerScript.product);
            }
        }
    }

    private void WhichWayIsthePlayerLooking()
    {
        if (ai.velocity.x > 0.01f)
        {
            mySpriteRenderer.flipX = false;
        }
        else if (ai.velocity.x < -0.01f)
        {
            mySpriteRenderer.flipX = true;
        }
    }

    private void AnimationsForPlayer()
    {
        if (isRunning)
        {
            myAnimator.SetBool("CanRun", true);
        }
        else
        {
            myAnimator.SetBool("CanRun", false);
        }
    }
}
