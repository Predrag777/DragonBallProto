using UnityEngine;

public class CombatControl : MonoBehaviour
{
    [SerializeField] int damage;
    [SerializeField] Transform shootPoint;
    [SerializeField] float fireballSpeed = 20f;


    [SerializeField] AudioClip swing1;
    [SerializeField] AudioClip swing2;
    [SerializeField] AudioClip swing3;/////



    AudioClip[] sounds;
    [SerializeField]  AudioClip fireWhoosh;
    AudioSource source;
    Animator animator;

    public static bool IsAttacking { get; private set; }

    bool canAttack=true;
    int count=1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source=GetComponent<AudioSource>();
        animator=GetComponent<Animator>();
        sounds = new AudioClip[] {swing1, swing2, swing3};

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && canAttack){/////
            source.PlayOneShot(fireWhoosh);
            animator.SetTrigger("fire");
        }
        
        attackController();//////////////
        //shootController();
    }


    void attackController()
    {
        if(!canAttack) return;/////////////////////////////////

        if (Input.GetMouseButtonDown(0))
        {
            canAttack=false;
            IsAttacking=true;
            if(count==1)
                animator.SetTrigger("punch");//////
            else
                animator.SetTrigger("punch"+count);

            

            source.PlayOneShot(sounds[count-1]);



            count++;
            if(count>3)
                count=1;
            Debug.Log("ATTACK");
        }
    }
    void refreshAttack()
    {
        canAttack=true;
        IsAttacking=false;
    }

    void shootController()
    {
            GameObject fb = PullControl.Instance.Get();
            if (fb == null) return;

            //animator.SetTrigger("fire");
            canAttack=false;///////////////
            fb.transform.position = shootPoint.position;
            fb.transform.rotation = shootPoint.rotation;

            Rigidbody rb = fb.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(shootPoint.forward * fireballSpeed, ForceMode.VelocityChange);
        
    }
}
