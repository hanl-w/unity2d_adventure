using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class damagezone : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        player controller = collision.GetComponent<player>();

        if (controller != null && controller.currenthealth >0)
        {
            controller.changehealth(-1);
            
        }
    }
}
