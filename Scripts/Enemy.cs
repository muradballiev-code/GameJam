using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    private int _damage = 3;
    private float _health = 10f;

    private float _chaseSpeed = 1.5f;
    private float _normalSpeed = 1f;

    private bool _isGetTarget = false;

    [SerializeField]
    private Transform[] _targetPortal;
    [SerializeField]
    private Transform _target;
    private Transform _newTarget;

    [SerializeField]
    private bool _isChasing;

    [SerializeField]
    protected Slider _healthSlider;

    [SerializeField]
    private GameObject _boostsPref;

    PatientHealth patient;

    private void Awake()
    {
        patient = FindFirstObjectByType<PatientHealth>();
    }

    private void Start()
    {
        _healthSlider.value = _health;

        Points points = FindFirstObjectByType<Points>();

        if (points != null && points.wayPoints.Count > 0)
        {
            _targetPortal = points.wayPoints.ToArray();

            if (_targetPortal.Length > 0)
            {
                _target = _targetPortal[Random.Range(0, _targetPortal.Length)];
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_target == null)
        return;

        float speed = _isChasing ? _chaseSpeed : _normalSpeed;

        if (_isGetTarget)
        {
            float distance = Vector2.Distance(transform.position, _target.position);

            if (distance < 2.5f)
            {
                return;
            }
        }
        else
        {
            CheckPlayer();
        }

        transform.position = Vector2.MoveTowards(transform.position, _target.position, speed * Time.deltaTime);
    }

    public void CheckPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 2f, LayerMask.GetMask("Player"));

        if (hits.Length > 0)
        {
            _isChasing = true;
            _target = hits[0].transform;
        }
        else
        {
            if (_isChasing && !_isGetTarget)
            {
                if (_targetPortal.Length > 0)
                {
                    _target = _targetPortal[Random.Range(0, _targetPortal.Length)];
                }
                _isChasing = false;
            }
            if (_isGetTarget)
            {
                _target = _newTarget;
                _isChasing = false;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        _health -= damage;

        _healthSlider.value = _health;

        if (_health < 1)
        {
           
            Death();
        }
    }

    public void Death()
    {
        int dropChance = 30;

        int random = Random.Range(0, 100);

        if (random < dropChance && !_isGetTarget)
        {
            GameObject loot = Instantiate(_boostsPref);
            loot.transform.position = transform.position;
        }
        patient.takedamage -= 2;
        patient.isDamageGo = false;

        Destroy(gameObject);
    }

    public void SetNewTarget(Transform newTarget)
    {
        _isGetTarget = true;
        _target = newTarget.transform;
        _newTarget = newTarget;
        patient.isDamageGo = true;
        patient.takedamage += 2;
        


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Player>().Takedamage(_damage);
            patient.takedamage -= 2;
            patient.isDamageGo = false;

            Destroy(this.gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 2.5f);
    }
}
