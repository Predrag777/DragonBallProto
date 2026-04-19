using UnityEngine;

public class VFXActivator : MonoBehaviour
{
    [SerializeField] ParticleSystem vfx;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var main = vfx.main;
        main.loop = false;
        vfx.Stop();
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Enemy"))
            vfx.Play();
    }
}
