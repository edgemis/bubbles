using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bubble : MonoBehaviour
{
    private const float MAX_HEALTH = 10;
    private const float BASE_DURATION = 10;


    [SerializeField] private Rigidbody2D body;   
    [SerializeField] private Animator animator;   
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private AudioSource audioSource;   
    //[SerializeField] private AudioClip audioClip;   
    [SerializeField] private bool player;
    [SerializeField] private float score;   

    public InputAction leftMoveAction;
    public InputAction rightMoveAction;

private bool active;
    private float health;
    private float duration;
    private float force = 0.5f;
    private Vector2 position = new();
    private Vector2 velocity = new();
    private void Awake()
    {

        if (player)
        {
                    active = true;
            health = 10f;
            leftMoveAction.performed += ctx => { OnLeftMove(ctx);};
            rightMoveAction.performed += ctx => { OnRightMove(ctx);};
        }
        else
        {
            var rngX = UnityEngine.Random.Range(-force, force);
            var rngY = UnityEngine.Random.Range(-force, force);
            body.AddForce(new Vector2(rngX, rngY), ForceMode2D.Impulse); 
            var scaleRng = UnityEngine.Random.Range(1f,3f);
            score *= (4f-scaleRng);
            transform.localScale *= scaleRng;
            duration = BASE_DURATION * scaleRng;
            StartCoroutine(Decay(duration));
        }

    }

    private IEnumerator Decay(float duration)
    {
        animator.enabled = false;
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0.25f);
        yield return new WaitForSeconds(0.25f);
        active = true;
        animator.enabled = true;
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1f);
        yield return new WaitForSeconds(duration -0.25f);
        active = false;
        //audioSource.Play();
        animator.Play("burst",0,0);
    }

    public void OnLeftMove(InputAction.CallbackContext context)
    {
        body.AddForce(new Vector2(-force, force), ForceMode2D.Impulse);
    }

    public void OnRightMove(InputAction.CallbackContext context)
    {
        body.AddForce(new Vector2(force, force), ForceMode2D.Impulse);
    }

    public void Burst()
    {
        GameLoop.Instance.RemoveBubble(this);
    }

    void OnEnable()
    {
        leftMoveAction.Enable();
        rightMoveAction.Enable();
    }

    void OnDisable()
    {
        leftMoveAction.Disable();
        rightMoveAction.Disable();
    }

    void FixedUpdate()
    {
        velocity = (Vector2)transform.position - position;
        position = transform.position;

    }

    private void AdjustColor()
    {
        Color tempColor = sprite.color;
        health = Math.Min(health, MAX_HEALTH);
        tempColor = new Color(tempColor.r, health/10f, health/10f);
        sprite.color = tempColor;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Obstacle"))
        {
          body.AddForce(new Vector2(-velocity.normalized.x, -velocity.normalized.y), ForceMode2D.Impulse);
          //if (player) 
          //{
          //  health -= 1;
          //  AdjustColor();
          //}
        }
        if(player && collision.gameObject.CompareTag("Bubble"))
        {
            var bubble = collision.gameObject.GetComponent<Bubble>();
            if (!bubble.active) return;
            transform.localScale *= 1.05f;

            health += bubble.score;
            AdjustColor();
            if (health <= 0) 
            {
                active = false;
                animator.Play("burst",0,0);
                GameLoop.Instance.GameOver();
            }
            GameLoop.Instance.AddScore(Math.Max(0,bubble.score) * 1000);

            bubble.active = false;
            bubble.audioSource.Play();
            bubble.animator.Play("burst",0,0);
        }
    }
}
