using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] ParticleSystem trail;
    [SerializeField] ParticleSystem explosion;
    AudioSource source;
    [SerializeField] AudioClip explosionClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        trail.Play();
        explosion.Stop();
        source=GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider collider)
    {

        Debug.Log("SSSSSS   =>   "+collider.tag);
        if (collider.CompareTag("Enemy"))
        {
            
        }
        trail.Stop();
        explosion.Play();

        source.PlayOneShot(explosionClip);

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = Vector3.zero;

        Invoke(nameof(ReturnToPool), explosion.main.duration);//
    }

    void ReturnToPool()
    {
        PullControl.Instance.Return(gameObject);
    }
}
