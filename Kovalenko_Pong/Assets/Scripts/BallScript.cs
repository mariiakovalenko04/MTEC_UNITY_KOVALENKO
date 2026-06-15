using UnityEngine;

public class BallScript : MonoBehaviour
{
    [SerializeField] private float _launchForce = 7.0f;

    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        Vector2 direction = new Vector2(
            Random.Range(-0.5f, 0.5f),
            1.0f
        ).normalized;

        _rb.AddForce(direction * _launchForce, ForceMode2D.Impulse);
    }
}