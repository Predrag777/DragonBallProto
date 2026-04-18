using UnityEngine;

public class MoveControl : MonoBehaviour
{
    CharacterController controller;
    [Header("BasicMovesControl")]
    [SerializeField] float moveSpeed=5f;
    [SerializeField] float sprintSpeed=8f;

    private float currentSpeed;

    [SerializeField] bool isFly=false;
    float gravity=-9.81f;
    [SerializeField] float jumpHeight=2f;
    float yVelocity=0f;

    [Header("Rotation")]
    [SerializeField] float rotationSpeed=10f;
    Animator animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator=GetComponent<Animator>();
        controller=GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))//Cheet code
            isFly=false;

        move();
        jump();
        fly();

        animator.SetBool("isFly", isFly);
    }

    void move()
    {
        float horizontal=Input.GetAxis("Horizontal");
        float vertical=Input.GetAxis("Vertical");

        // Movement relative to camera direction
        Transform cam = Camera.main.transform;
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * vertical + right * horizontal;

        // Rotate player towards movement direction
        if (direction.magnitude >= 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        currentSpeed=Input.GetKeyDown(KeyCode.LeftShift) ? sprintSpeed:moveSpeed;

        direction.y=yVelocity;

        animator.SetFloat("speed",controller.velocity.magnitude);
        /*if(direction.x!=0 || direction.y!=0)
            animator.SetFloat("speed",2f);
        else
            animator.SetFloat("speed",0f);*/
        controller.Move(direction*currentSpeed*Time.deltaTime);
    }

    void jump()
    {
        if(isFly) return;
        if (controller.isGrounded && yVelocity<0)
        {
            yVelocity=-2f;
        }

        if (Input.GetKeyDown(KeyCode.Space) )
        {
            if(controller.isGrounded){
                isFly=false;
                yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }else
                isFly=true;
            
        }
        
        yVelocity+=gravity*Time.deltaTime;
        if(isFly)
            yVelocity=0f;
    }

    void fly()
    {
        if(!isFly){return;}
        
        if(Input.GetKey(KeyCode.Space))
            yVelocity=1f;
        else
            yVelocity=0f;
    }


}
