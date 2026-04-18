using UnityEngine;

public class CombatControl : MonoBehaviour
{
    [SerializeField] int damage;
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
        //if(!canAttack) return;
        attackController();
    }


    void attackController()
    {
        if (Input.GetMouseButtonDown(0))
        {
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
}
