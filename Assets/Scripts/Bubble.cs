using System;
using System.Collections;
using System.Collections.Generic;
//using System.Numerics;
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
        [SerializeField] private bool permanent;
        [SerializeField] private bool grass;
    [SerializeField] private float score;   

    public InputAction leftMoveAction;
    public InputAction rightMoveAction;

public float Score {get{return score;}}

private bool active;
    private float health;
    private float duration;
    private float force = 0.5f;
    private Vector2 position = new();
    private Vector2 velocity = new();
    private Vector2 ogScale = new();

    private Action onCollect;

    private void Awake()
    {

        if (player)
        {
            ogScale = transform.localScale;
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
            var scaleRng = UnityEngine.Random.Range(1f,2.5f);
            score *= (3.5f-scaleRng);
            transform.localScale *= scaleRng;
            duration = BASE_DURATION * scaleRng;
            if (!permanent) StartCoroutine(Decay(duration));
        }

    }

    public void Init(Action onCollectAction)
    {
        onCollect = onCollectAction;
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

    public void StartBurst()
    {
        animator.Play("burst",0,0);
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
          if (player) collision.gameObject.GetComponent<AudioSource>().Play();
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
            bubble.onCollect();

            if (bubble.grass)
            {
                GameLoop.Instance.RemoveBad();       
                transform.localScale /= 2f;
                if (transform.localScale.x < ogScale.x) transform.localScale = ogScale; 
            }
            else
            {
                transform.localScale *= bubble.Score > 0 ? 1.05f : 1.05f;
            }


            health += bubble.score;
            AdjustColor();
            if (health <= 0 || transform.localScale.x > 3) 
            {
                // TODO: game over if out of bounds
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
