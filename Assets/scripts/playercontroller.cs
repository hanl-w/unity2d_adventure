using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class player : MonoBehaviour
{
    public InputAction MoveAction;
    Rigidbody2D rigidbody2D;
    public int maxhealth = 5;
    public int currenthealth;
    Vector2 move;
    Vector2 movedirection=new Vector2(0,1);
    public float speed = 3.0f;
    public float timeinvincible = 2.0f;
    bool isinvincible;
    float damagecooldown;
    Animator animator;

    public GameObject projectileprefab;
    public InputAction launchaction;

    public InputAction talkaction;
    private NPCcharacter lastNPC;
    AudioSource audioSource;

    public AudioClip correctclip;
    public AudioClip hitclip;

    public AudioClip walkclip;

    public event Action ontalkedtoNPC;

    // Start is called before the first frame update

    void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        currenthealth = maxhealth;
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        MoveAction.Enable();
        launchaction.Enable();
        talkaction.Enable();
    }

    void OnDisable()
    {
        MoveAction.Disable();
        launchaction.Disable();
        talkaction.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();

        if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            movedirection.Set(move.x, move.y);
            movedirection.Normalize();
            PlayWalkSound();

        }else
        {
            StopWalkSound();
        }
        animator.SetFloat("Look X",movedirection.x);
        animator.SetFloat("Look Y", movedirection.y);
        animator.SetFloat("Speed", move.magnitude);

        

        if (isinvincible)
        {
            damagecooldown -= Time.deltaTime;
            if (damagecooldown < 0)
            {
                isinvincible = false;
            }
        }

        if (launchaction.WasPressedThisFrame())
        {
            launch();
        }

        RaycastHit2D hit = Physics2D.Raycast(rigidbody2D.position + Vector2.up * 0.2f, movedirection, 1.5f, LayerMask.GetMask("NPC"));
        if (hit.collider != null)
        {
            NPCcharacter npc = hit.collider.GetComponent<NPCcharacter>();
            npc.dialoguebubble.SetActive(true);
            lastNPC = npc;
            FindFriend(hit);
        }
        else
        {
            if (lastNPC != null)
            {
                lastNPC.dialoguebubble.SetActive(false);
                lastNPC = null;
            }
        }
      
    }
    void FixedUpdate()
    {

        Vector2 position = (Vector2)rigidbody2D.position + move*speed * Time.deltaTime;
        rigidbody2D.MovePosition(position);
   
    }
    public void changehealth(int amount)
    {
        if(amount<0)
        {
            if (isinvincible)
            {
                return;
            }
            isinvincible = true;
            damagecooldown = timeinvincible;
            audioSource.PlayOneShot(hitclip);
            animator.SetTrigger("Hit");
        }

        currenthealth=Mathf.Clamp(currenthealth + amount, 0, maxhealth);
        UIHandler.instance.SetHealthValue(currenthealth / (float)maxhealth);
    }

    public void launch()
    {
        GameObject projectileobject = Instantiate(projectileprefab,rigidbody2D.position+Vector2.up*0.5f,Quaternion.identity);
        projectile projectile = projectileobject.GetComponent<projectile>();
        projectile.launch(movedirection, 300);
        animator.SetTrigger("Launch");
        
    }

    public void FindFriend(RaycastHit2D hit)
    {
        
        if (talkaction.WasPressedThisFrame())
        {
            ontalkedtoNPC?.Invoke();
        }

    }
    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void PlayWalkSound()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(walkclip);
        }
    }
    public void StopWalkSound()
    {
        audioSource.Stop();
    }

    
}
