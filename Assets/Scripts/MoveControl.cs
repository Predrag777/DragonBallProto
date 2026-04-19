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

    [SerializeField] ParticleSystem powerUp;
    bool isTurnOn=false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator=GetComponent<Animator>();
        controller=GetComponent<CharacterController>();

        powerUp.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))//Cheet code
            isFly=false;

        move();
        jump();
        fly();
        lockOnRotation();

        if (Input.GetKey(KeyCode.E) && !isTurnOn)
        {
            isTurnOn=true;
            powerUp.Play();
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            isTurnOn=false;
            powerUp.Stop();
        }

        animator.SetBool("isFly", isFly);
    }

    void move()
    {
        float horizontal=Input.GetAxis("Horizontal");
        float vertical=Input.GetAxis("Vertical");

        Vector3 direction;

        FollowPlayer cam_follow = Camera.main.GetComponent<FollowPlayer>();
        bool lockedOn = cam_follow != null && cam_follow.LockedTarget != null;

        if (lockedOn && isFly)
        {
            // In flight + lock-on: forward goes directly towards enemy (all axes)
            Vector3 dirToEnemy = (cam_follow.LockedTarget.position - transform.position).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, dirToEnemy).normalized;
            Vector3 up = Vector3.Cross(dirToEnemy, right);
            direction = dirToEnemy * vertical + right * horizontal;
        }
        else
        {
            // Movement relative to camera direction
            Transform cam = Camera.main.transform;
            Vector3 forward = cam.forward;
            Vector3 right = cam.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            direction = forward * vertical + right * horizontal;
        }

        // Rotate player towards movement direction (only when not locked on)
        if (!lockedOn)
        {
            if (direction.magnitude >= 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        currentSpeed=Input.GetKeyDown(KeyCode.LeftShift) ? sprintSpeed:moveSpeed;

        direction.y=yVelocity;

        /*if(!controller.isGrounded)
            animator.SetFloat("speed",0f);
        else*/
        if(horizontal != 0f || vertical != 0f)
        {
            if(Input.GetKey(KeyCode.LeftShift))
                animator.SetFloat("speed", 6f);
            else
                animator.SetFloat("speed", 2f);
        }
        else
            animator.SetFloat("speed", 0f);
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
                animator.SetTrigger("jump");
            }else{
                animator.SetTrigger("flip");
                isFly=true;
            }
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

    void lockOnRotation()
    {
        FollowPlayer cam_follow = Camera.main.GetComponent<FollowPlayer>();
        if (cam_follow == null || cam_follow.LockedTarget == null) return;

        Vector3 dirToEnemy = cam_follow.LockedTarget.position - transform.position;

        if (!isFly)
            dirToEnemy.y = 0f;

        if (dirToEnemy.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(dirToEnemy);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }


}
