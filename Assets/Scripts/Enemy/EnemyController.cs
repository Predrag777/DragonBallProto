using UnityEngine;

public class EnemyController : MonoBehaviour
{
    CharacterController controller;
    Animator animator;
    public int health=100;

    int c=1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator=GetComponent<Animator>();
        controller=GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        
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
            animator.SetTrigger("death");
        }
    }




}
