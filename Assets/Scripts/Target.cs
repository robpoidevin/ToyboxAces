using UnityEngine;
using System.Collections;

public class Target : MonoBehaviour
{
    public GameObject player;
    bool spinning = false;
    public Vector3 axis;
    public float rotationSpeed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!spinning)
        {
            transform.LookAt(player.transform);
        }
        else if (spinning)
        {
            transform.Rotate(axis * rotationSpeed);
        }
        
        
    }
    
    void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(Spin());

    }
    
    IEnumerator Spin()
    {
        spinning = true;
        yield return new WaitForSeconds(2.0f);
        spinning = false;
        
    }
}
