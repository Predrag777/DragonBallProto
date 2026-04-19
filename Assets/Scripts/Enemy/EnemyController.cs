using UnityEngine;

public class EnemyController : MonoBehaviour
{
    CharacterController controller;
    Animator animator;
    public int health=100;

    [Header("AI")]
    [SerializeField] float detectionRange=10f;
    [SerializeField] float attackRange=2f;
    [SerializeField] float moveSpeed=4f;
    [SerializeField] float rotationSpeed=8f;
    [SerializeField] float attackCooldown=1.5f;

    Transform player;
    float attackTimer=0f;
    int attackCount=1;
    bool isDead=false;
    float yVelocity=0f;
    float gravity=-9.81f;

    // Push system
    bool isPushed=false;
    float pushTimer=0f;
    float pushDuration=3f;
    float pushSpeed=10f;
    Vector3 pushDirection;

    // Hit combo tracking (player hitting me)
    int hitCombo=0;
    float hitComboTimer=0f;
    float hitComboWindow=3f;

    int c=1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator=GetComponent<Animator>();
        controller=GetComponent<CharacterController>();
        player=GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if(isDead || player==null) return;

        // Gravitacija
        if(controller.isGrounded && yVelocity<0)
            yVelocity=-2f;
        else
            yVelocity+=gravity*Time.deltaTime;

        controller.Move(Vector3.up*yVelocity*Time.deltaTime);

        // Push efekat
        if(isPushed)
        {
            pushTimer-=Time.deltaTime;
            Vector3 moveDir=pushDirection*pushSpeed;
            moveDir.y=yVelocity;
            controller.Move(moveDir*Time.deltaTime);
            animator.SetFloat("speed", 0f);
            if(pushTimer<=0f)
            {
                isPushed=false;
                animator.SetBool("end", true);
            }
            return;
        }

        // Hit combo reset
        if(hitComboTimer>0f)
        {
            hitComboTimer-=Time.deltaTime;
            if(hitComboTimer<=0f)
                hitCombo=0;
        }

        float dist=Vector3.Distance(transform.position, player.position);
        attackTimer-=Time.deltaTime;

        if(dist<=detectionRange)
        {
            // Rotiraj se ka igracu
            Vector3 dir=player.position-transform.position;
            dir.y=0f;
            if(dir.magnitude>0.1f)
            {
                Quaternion targetRot=Quaternion.LookRotation(dir);
                transform.rotation=Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed*Time.deltaTime);
            }

            if(dist>attackRange)
            {
                // Trci ka igracu
                Vector3 moveDir=dir.normalized*moveSpeed;
                moveDir.y=yVelocity;
                controller.Move(moveDir*Time.deltaTime);
                animator.SetFloat("speed", moveSpeed);
            }
            else
            {
                // U attack range - napadaj
                animator.SetFloat("speed", 0f);
                if(attackTimer<=0f)
                {
                    attack();
                    attackTimer=attackCooldown;
                }
            }
        }
        else
        {
            animator.SetFloat("speed", 0f);
        }
    }

    void attack()
    {
        if(attackCount==1)
            animator.SetTrigger("punch");
        else
            animator.SetTrigger("punch"+attackCount);

        attackCount++;
        if(attackCount>3)
            attackCount=1;
    }

    void OnTriggerEnter(Collider other){
        Debug.Log("POGODIO GA   "+other.tag);
        if(other.CompareTag("fists") || other.CompareTag("Fireball")){////////////////////
            animator.SetTrigger("hit1");
            hitComboTimer=hitComboWindow;
            hitCombo++;
            if(hitCombo>=3)
            {
                hitCombo=0;
                ApplyPush(other.transform.position);
            }
        }
    }

    public void ApplyPush(Vector3 fromPosition)
    {
        Vector3 dir=(transform.position-fromPosition).normalized;
        dir.y=0f;
        isPushed=true;
        pushTimer=pushDuration;
        pushDirection=dir;
        animator.SetTrigger("flyBack");
        animator.SetBool("end", false);
    }

    void hit(){
        health-=10;
        if(health<=0){
            isDead=true;
            animator.SetTrigger("death");
        }
    }




}
