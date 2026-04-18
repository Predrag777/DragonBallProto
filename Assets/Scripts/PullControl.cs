using System.Collections.Generic;
using UnityEngine;

public class PullControl : MonoBehaviour
{
    [SerializeField] GameObject fireballPrefab;
    [SerializeField] int poolSize = 100;

    List<GameObject> pool;

    public static PullControl Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        pool = new List<GameObject>(poolSize);
        for (int i = 0; i < poolSize; i++)
        {
            GameObject fb = Instantiate(fireballPrefab, transform);
            fb.SetActive(false);
            pool.Add(fb);
        }
    }

    public GameObject Get()
    {
        foreach (GameObject fb in pool)
        {
            if (!fb.activeInHierarchy)
            {
                fb.SetActive(true);
                return fb;
            }
        }
        return null;
    }

    public void Return(GameObject fb)
    {
        fb.SetActive(false);
    }
}
