using System;
using UnityEngine;
using System.Collections;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;
public class Bird : MonoBehaviour
{
    [SerializeField] private float _flapForce = 6f;
    [SerializeField] private float _horizontalSpeed = 5f;
    [SerializeField] private float _deathForce = 8f;
    [SerializeField] private SpikesManager _spikeManager;


    private Rigidbody2D _rb;

    private int _direction = 1;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        EnhancedTouch.EnhancedTouchSupport.Enable();
        EnhancedTouch.Touch.onFingerDown += OnFingerDown;
    }

    private void OnDisable()
    {
        EnhancedTouch.Touch.onFingerDown -= OnFingerDown;
        EnhancedTouch.EnhancedTouchSupport.Disable();
    }


    private void FixedUpdate()
    {
        if (GameManager.Instance.GameState != GameState.Playing)
        { 
            return;
        }
        _rb.linearVelocity = new Vector2(
            _horizontalSpeed * _direction,
            _rb.linearVelocity.y);
    }

    private void OnFingerDown(EnhancedTouch.Finger _)
    {
        if (GameManager.Instance.GameState != GameState.Playing)
        {
            return;
        }

        Flap();
    }

    private void Flap()
    {
        _rb.linearVelocity = new Vector2(
            _rb.linearVelocity.x,
            0f);

        _rb.AddForce(
            Vector2.up * _flapForce,
            ForceMode2D.Impulse);

    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.Instance.GameState != GameState.Playing)
        {
            return;
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            _direction *= -1;
            transform.localScale = new Vector3(_direction, 1f, 1f);
            ScoreManager.Instance.AddPoint();
            if (_direction > 0)
            {
                _spikeManager.GenerateRight();
            }
            else
            {
                _spikeManager.GenerateLeft();
            }
        }
        
        if (collision.gameObject.CompareTag("Spike"))
        {
            Die(collision);
        }
    }

    public void Die(Collision2D collision)
    {
        ContactPoint2D hit = collision.GetContact(0);
        Vector2 launchDirection = hit.normal;
        _rb.linearVelocity = Vector2.zero;
        _rb.AddForce(launchDirection * _deathForce,ForceMode2D.Impulse);
        GameManager.Instance.PlayerDied();
    }
    public void ResetBird()
    {
        _direction = 1;

        transform.position = Vector3.zero;
        transform.localScale = Vector3.one;

        _rb.linearVelocity = Vector2.zero;
        _rb.angularVelocity = 0f;
        _rb.gravityScale = 2.5f;
    }

}