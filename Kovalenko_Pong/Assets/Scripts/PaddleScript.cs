using UnityEngine;

public class PaddleScript: MonoBehaviour
{
    private float _direction = 0.0f;

    [SerializeField] private float _speed = 8.0f;

    [SerializeField] private KeyCode _leftDirection = KeyCode.LeftArrow;
    [SerializeField] private KeyCode _rightDirection = KeyCode.RightArrow;

    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocityX = _direction * _speed;
    }

    private void Update()
    {
        _direction = 0.0f;

        if (Input.GetKey(_rightDirection))
        {
            _direction += 1.0f;
        }

        if (Input.GetKey(_leftDirection))
        {
            _direction -= 1.0f;
        }
    }
}