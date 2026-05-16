using UnityEngine.UI;
using UnityEngine;

public class Player : MonoBehaviour
{
    private float _speed = 2f; 

    [SerializeField]
    private float _health;
    [SerializeField]
    private float _maxHealth = 100f;


    private float _fireRate;
    private float _nextFireTime = 5f;

    private float _horizontal;
    private float _vertical;

    [SerializeField]
    private GameObject _firePref;
    [SerializeField]
    private Transform _firePoint;

    private Vector2 _mousePos;
    private Rigidbody2D _playerRb;
    
    [SerializeField]
    private Image _image;
    private RectTransform _sizeHealthBar;
    private float _maxHealthBar;

    private void Awake()
    {
        _playerRb = GetComponent<Rigidbody2D>();
    }

    // Start is called before the first frame update
    void Start()
    {
        _health = _maxHealth;

        _sizeHealthBar = _image.GetComponent<RectTransform>();
        _maxHealthBar = _sizeHealthBar.rect.width;

        transform.position = new Vector2(24f, -0.05f);
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= _fireRate)
        {
            Shoot();
            _fireRate = Time.time + 1 / _nextFireTime;
        }

        PlayerMovement();
    }

    private void FixedUpdate()
    {
        Vector2 direction = (_mousePos - (Vector2)_playerRb.position);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // Ѕерем радианы по XY и переводи их в градусы
        float offset = -90f;

        _playerRb.rotation = angle + offset;
        _playerRb.velocity = new Vector2(_horizontal * _speed, _vertical * _speed);
    }

    public void PlayerMovement()
    {
        _horizontal = Input.GetAxisRaw("Horizontal");
        _vertical = Input.GetAxisRaw("Vertical");

        _mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    public void Shoot()
    {
        Instantiate(_firePref, _firePoint.position, _firePoint.rotation);
    }

    //Player get damage from Enemy
    public void Takedamage(float damage)
    {
        _health -= damage;
        _sizeHealthBar.sizeDelta -= new Vector2(_maxHealthBar / (_health / damage), 0);
    }

    public void AddHealth(float health)
    {
        if (_health + health > _maxHealth)//if health is more that it has to;
        {
            _health += _maxHealth - _health;
            _sizeHealthBar.sizeDelta = new Vector2(_maxHealthBar, _sizeHealthBar.rect.height);
        }
        else
        {
            _sizeHealthBar.sizeDelta += new Vector2(_maxHealthBar / (_maxHealth / health), 0);
            _health += health;
        }
    }
}
