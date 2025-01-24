using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bubble : MonoBehaviour
{
    private const float MAX_HEALTH = 10;
    private const float BASE_DURATION = 10;


    [SerializeField]
    private Rigidbody2D body;   
        [SerializeField]
    private Animator animator;   
    [SerializeField]
    private bool player;
    [SerializeField]
    private SpriteRenderer sprite;
    [SerializeField]
    private float score;   
    public InputAction leftMoveAction;
    public InputAction rightMoveAction;

    private float health;
    private float duration;
    private float force = 0.5f;
    private Vector2 position = new();
    private Vector2 velocity = new();
    private void Awake()
    {
        if (player)
        {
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
            transform.localScale *= scaleRng;
            duration = BASE_DURATION * scaleRng;
            StartCoroutine(Decay(duration));
        }

    }

    private IEnumerator Decay(float duration)
    {
        yield return new WaitForSeconds(duration);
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
        Destroy(this.gameObject);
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


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Obstacle"))
        {
          body.AddForce(new Vector2(-velocity.normalized.x, -velocity.normalized.y), ForceMode2D.Impulse);
        }
        if(player && collision.gameObject.CompareTag("Bubble"))
        {
            var bubble = collision.gameObject.GetComponent<Bubble>();
            transform.localScale *= 1.05f;
            Color tempColor = sprite.color;
            health += bubble.score;
            health = Math.Min(health, MAX_HEALTH);
            tempColor = new Color(tempColor.r, health/10f, tempColor.b);
            sprite.color = tempColor;
            if (health <= 0) animator.Play("burst",0,0);
            ScoreKeeper.AddScore(Math.Max(0,bubble.score));

            bubble.animator.Play("burst",0,0);
        }
    }
}
