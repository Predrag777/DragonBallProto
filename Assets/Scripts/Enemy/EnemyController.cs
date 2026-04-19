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
                Vector3 moveDir=dir.normalized;
                moveDir.y=-2f; // gravity
                controller.Move(moveDir*moveSpeed*Time.deltaTime);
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
        }
    }

    void hit(){
        health-=10;
        if(health<=0){
            isDead=true;
            animator.SetTrigger("death");
        }
    }




}
