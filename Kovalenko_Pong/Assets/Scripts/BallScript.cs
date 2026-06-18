using UnityEngine;

public class BallScript : MonoBehaviour
{
    [SerializeField] private float _launchForce = 7.0f;

    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        float xDirection = Random.Range(-1.0f, 1.0f);

        if (Mathf.Abs(xDirection) < 0.4f)
        {
            xDirection = 0.4f * Mathf.Sign(xDirection == 0 ? 1 : xDirection);
        }

        Vector2 direction = new Vector2(
            xDirection,
            1.0f
        ).normalized;

        _rb.AddForce(direction * _launchForce, ForceMode2D.Impulse);
    }
}