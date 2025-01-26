using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bubble : MonoBehaviour
{
    private const float MAX_HEALTH = 10f;
    private const float MAX_SCALE = 3f;
    private const float BASE_DURATION = 10f;
    private const float FORCE = 0.5f;
    private const float INVINCIBLE_TIME = 0.25f;
    private const string ANIM_BURST = "burst";
    private const string TAG_BUBBLE = "Bubble";
     private const string TAG_OBSTACLE = "Obstacle";
    
    [SerializeField] private Rigidbody2D body;   
    [SerializeField] private Animator animator;   
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private AudioSource audioSource;    
    [SerializeField] private bool player;
    [SerializeField] private bool permanent;
    [SerializeField] private bool grass;
    [SerializeField] private float score;   

    private bool active;
    private float health;
    private float duration;
    private bool moving;
    private Vector2 position = new();
    private Vector2 velocity = new();
    private Vector2 ogScale = new();
    private Action onCollect;

    public InputAction leftMoveAction;
    public InputAction rightMoveAction;
    public InputAction leftTouchMoveAction;
    public InputAction rightTouchMoveAction;
    public float Score {get{return score;}}
    public bool Grass {get{return grass;}}

    private void Awake()
    {
        if (player)
        {
            ogScale = transform.localScale;
            active = true;
            health = MAX_HEALTH;
            leftMoveAction.performed += ctx => { OnLeftMove(ctx);};
            rightMoveAction.performed += ctx => { OnRightMove(ctx);};
            leftTouchMoveAction.performed += ctx => { OnLeftTouchMove(ctx);};
            rightTouchMoveAction.performed += ctx => { OnRightTouchMove(ctx);};
        }
        else
        {
            var rngX = UnityEngine.Random.Range(-FORCE, FORCE);
            var rngY = UnityEngine.Random.Range(-FORCE, FORCE);
            body.AddForce(new Vector2(rngX, rngY), ForceMode2D.Impulse); 
            var scaleRng = UnityEngine.Random.Range(1f,2.5f);
            score *= (3.5f-scaleRng);
            transform.localScale *= scaleRng;
            duration = BASE_DURATION * scaleRng;
            if (!permanent) StartCoroutine(Decay(duration));
        }
    }
    
    private void OnEnable()
    {
        leftMoveAction.Enable();
        rightMoveAction.Enable();
        leftTouchMoveAction.Enable();
        rightTouchMoveAction.Enable();
    }

    private void OnDisable()
    {
        leftMoveAction.Disable();
        rightMoveAction.Disable();
        leftTouchMoveAction.Disable();
        rightTouchMoveAction.Disable();
    }

    public void Init(Action onCollectAction)
    {
        onCollect = onCollectAction;
    }

    private IEnumerator Decay(float duration)
    {
        animator.enabled = false;
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0.25f);
        yield return new WaitForSeconds(INVINCIBLE_TIME);
        active = true;
        animator.enabled = true;
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1f);
        yield return new WaitForSeconds(duration - INVINCIBLE_TIME);
        active = false;
        animator.Play(ANIM_BURST,0,0);
    }

    public void OnLeftMove(InputAction.CallbackContext context)
    {
        body.AddForce(new Vector2(-FORCE, FORCE), ForceMode2D.Impulse);
    }

    public void OnRightMove(InputAction.CallbackContext context)
    {      
        body.AddForce(new Vector2(FORCE, FORCE), ForceMode2D.Impulse);
    }

    public void OnLeftTouchMove(InputAction.CallbackContext context)
    {
        if (!moving) 
        {
            body.AddForce(new Vector2(-FORCE, FORCE), ForceMode2D.Impulse);
            StartCoroutine(BlockMovement());
        }
    }

    public void OnRightTouchMove(InputAction.CallbackContext context)
    {      
       if (!moving) 
        {
            body.AddForce(new Vector2(FORCE, FORCE), ForceMode2D.Impulse);
            StartCoroutine(BlockMovement());
        }
    }

    private IEnumerator BlockMovement()
    {
        // using delta for touch controls triggers too many events, so we do a little hacky hack
        moving = true;
        yield return new WaitForSeconds(0.1f);
        moving = false;
    }

    public void StartBurst()
    {
        animator.Play(ANIM_BURST,0,0);
    }

    public void Burst()
    {
        GameLoop.Instance.RemoveBubble(this);
    }

    private void FixedUpdate()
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
        if(collision.gameObject.CompareTag(TAG_OBSTACLE))
        {
          body.AddForce(new Vector2(-velocity.normalized.x, -velocity.normalized.y), ForceMode2D.Impulse);
          if (player) collision.gameObject.GetComponent<AudioSource>().Play();
        }
        else if(player && collision.gameObject.CompareTag(TAG_BUBBLE))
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
                transform.localScale *= 1.05f;
            }

            health += bubble.score;
            AdjustColor();
            if (health <= 0 || transform.localScale.x > MAX_SCALE) 
            {
                active = false;
                animator.Play(ANIM_BURST,0,0);
                GameLoop.Instance.GameOver();
            }
            GameLoop.Instance.AddScore(Math.Max(0,bubble.score) * 1000);

            bubble.active = false;
            bubble.audioSource.Play();
            bubble.animator.Play(ANIM_BURST,0,0);
        }
    }
}
