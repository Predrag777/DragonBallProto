using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] ParticleSystem trail;
    [SerializeField] ParticleSystem explosion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        trail.Play();
        explosion.Stop();
    }

    void OnTriggerEnter(Collider collider)
    {

        Debug.Log("SSSSSS   =>   "+collider.tag);
        trail.Stop();
        explosion.Play();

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
