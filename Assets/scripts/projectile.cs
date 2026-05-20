using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class projectile : MonoBehaviour
{

    Rigidbody2D rigidbody;
    public GameObject player;
    Vector2 startposition;
    AudioSource audioSource;
    AudioClip launchclip;
    // Start is called before the first frame update
    void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(launchclip);
        startposition = rigidbody.position;
    }
    

    // Update is called once per frame
    void Update()
    {
        if (player!=null)
        {
            if (Vector3.Distance(startposition, rigidbody.position) > 10.0f)
            {
                Destroy(gameObject);
            }

        }
        
        
    }

    public void launch(Vector2 direction, float force)
    {
        rigidbody.AddForce(direction * force);

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        enemycontroller enemy = collision.GetComponent<enemycontroller>();
        if (enemy != null)
        {
            enemy.fix();
            enemy.hiteffect.Play();
        }
        Destroy(gameObject);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
