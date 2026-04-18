using UnityEngine;

public class CombatControl : MonoBehaviour
{
    [SerializeField] int damage;
    [SerializeField] Transform shootPoint;
    [SerializeField] float fireballSpeed = 20f;
    Animator animator;

    bool canAttack=true;
    int count=0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator=GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            animator.SetTrigger("fire");
        
        attackController();
        //shootController();
    }


    void attackController()
    {
        if(!canAttack) return;/////////////////////////////////

        if (Input.GetMouseButtonDown(0))
        {
            //canAttack=false;
            if(count==1)
                animator.SetTrigger("punch");
            else
                animator.SetTrigger("punch"+count);

            count++;
            if(count>3)
                count=1;
            Debug.Log("ATTACK");
        }
    }
    void refreshAttack()
    {
        canAttack=true;
    }

    void shootController()
    {
            GameObject fb = PullControl.Instance.Get();
            if (fb == null) return;

            //animator.SetTrigger("fire");

            fb.transform.position = shootPoint.position;
            fb.transform.rotation = shootPoint.rotation;

            Rigidbody rb = fb.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(shootPoint.forward * fireballSpeed, ForceMode.VelocityChange);
        
    }
}
