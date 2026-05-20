using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class healthcollect : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        player controller = collision.GetComponent<player>();

        if (controller != null && controller.currenthealth<controller.maxhealth)
        {
            controller.changehealth(1);
            controller.PlaySound(controller.correctclip);
            Destroy(gameObject);
        }
    }
}
