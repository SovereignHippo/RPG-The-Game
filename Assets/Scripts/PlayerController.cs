using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] float moveSpeed;

    private bool isMoving;

    private Vector3 input;

    private Vector3 targetPosition;

    private Animator animator;


    [SerializeField] private LayerMask solidObjectLayer;
    [SerializeField] private LayerMask interatableLayer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void HandleUpdate()
    {

        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        
        if (input.y > .3f) input.y = 1;
        else if (input.y < -.3f) input.y = -1;
        if (input.x > .3f) input.x = 1;
        else if (input.x < -.3f) input.x = -1;
        if(input.x != 0) input.y = 0;

       
        
        
        targetPosition = transform.position + input;
        
        if(!isMoving)
        {
            if (input.sqrMagnitude > Mathf.Epsilon)
            {
                animator.SetFloat("moveX", input.x);
                animator.SetFloat("moveY", input.y);


            }

            if (IsWalkable(targetPosition))
            {
                StartCoroutine(Move(targetPosition));
            }
            
        }

        animator.SetBool("isMoving", isMoving);

        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }

    }

    private void Interact()
    {
        var facingDirection = new Vector3(animator.GetFloat("moveX"), animator.GetFloat("moveY"));
        var interactPosition = transform.position + facingDirection;

        var collider = Physics2D.OverlapCircle(interactPosition, .2f, interatableLayer);

        if(collider != null)
        {
            collider.GetComponent<Interactable>()?.Interact();
        }

    }

    IEnumerator Move(Vector3 targetPosition)
    {
        isMoving = true;

        while((targetPosition - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position,targetPosition,moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPosition;

        isMoving = false;
    }

    private bool IsWalkable(Vector3 targetPosition)
    {
        targetPosition += new Vector3(0, -.5f, 0);

        if(Physics2D.OverlapCircle(targetPosition, 0.1f, solidObjectLayer | interatableLayer) != null)
        {
            return false;
        }

        return true;
    }
}
