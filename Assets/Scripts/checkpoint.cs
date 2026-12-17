using TMPro;
using UnityEngine;

public class checkpoint : MonoBehaviour
{
    public bool dead;
    public GameObject target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (dead == true)
        {
            transform.position = target.transform.position;
            dead = false;
        }
    }
}
