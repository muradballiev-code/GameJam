using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBall : MonoBehaviour
{
    public static int _damage = 2;
    private float _speed = 10f;

    private bool _isDestroyed;

    // Start is called before the first frame update
    void Start()
    {
        Invoke(nameof(DestroyBall), 5f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * _speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = other.gameObject.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(_damage);
            }
        }

        DestroyBall();
    }

    public void DestroyBall()
    {
        if (_isDestroyed)
            return;

        _isDestroyed = true;
        Destroy(gameObject, 0.5f);
    }
}
