using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boost : MonoBehaviour
{
    /*
    [SerializeField]
    private int ID;
    private Rigidbody2D _rigidbody;
    private float _spawnStrength = 0.5f;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        //_rigidbody.AddForce(Random.insideUnitCircle * 0.2f, ForceMode2D.Impulse);
        //_rigidbody.AddForce(new Vector2(Random.Range(-0.3f, 0.3f), 0f), ForceMode2D.Impulse);
        //_rigidbody.AddTorque(new Vector3(Random.Range(-1f, 1f), _spawnStrength, Random.Range(-1f, 1f)), ForceMode.Impulse);

        Invoke(nameof(DestroyBoost), 10f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            switch (ID)
            {
                case 0:
                    Debug.Log("adasd");
                break;
                case 1:
                    Debug.Log("adasd111");
                break;
                case 2:
                    Debug.Log("adasd333");
                break;
            }
        }

        DestroyBoost();
    }

    public void DestroyBoost()
    {
        Destroy(gameObject);
    }
    */


    /*
    private int _random;

    [SerializeField]
    private Sprite[] _sprites;

    private SpriteRenderer _spriteRenderer;

    [SerializeField] 
    private Transform _containerOfEnemies;

    private int _luckyTool = 25;
    private Player _player;

    void Start()
    {
        _player = FindFirstObjectByType<Player>();
        _containerOfEnemies = GameObject.FindGameObjectWithTag("Container").GetComponent<Transform>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _random = Random.Range(0, 23);

        if (_random <= 20)
        {
            _random = Random.Range(0, 3);
        }
        else if (_random > 20)
        {
            _random = _luckyTool;
        }

        Debug.Log($"{_random}");

        InitializeSprite();

        Invoke(nameof(DestroyBoost), 8f);
    }

    public void InitializeSprite()
    {
        switch (_random)
        {
            case 0:
                _spriteRenderer.sprite = _sprites[_random];
                break;
            case 1:
                _spriteRenderer.sprite = _sprites[_random];
                break;
            case 2:
                _spriteRenderer.sprite = _sprites[_random];
                break;
            case 25:
                _spriteRenderer.sprite = _sprites[_random];
                break;
            default:
                break;

        }
    }

    public void AddHealth()
    {
        int heal = 10;
        _player.AddHealth(heal);
    }

    public void AddDamage()
    {
        Ball._damage = 10;

        int RandomTime = Random.Range(5, 11);

        StartCoroutine(DamageReset(RandomTime));
    }
    public void DestroyAllEnemies()
    {
        int countChilds = _containerOfEnemies.childCount;
        if (countChilds > 0)
        {
            for (int i = 0; i < countChilds; i++)
            {
                Destroy(_containerOfEnemies.transform.GetChild(i).gameObject, 0.5f);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            switch (_random)
            {
                case 0:
                    AddHealth(); //Add health to Player
                    break;
                case 1:
                    AddDamage();
                    break;
                case 2:
                    //AddDamage();
                    break;
                case 25:
                    DestroyAllEnemies();
                break;
                default:
                    Debug.Log("Nothing");
                    break;
            }

            DestroyBoost();
        }
    }

    public void DestroyBoost()
    {
        Destroy(gameObject);
    }

    IEnumerator DamageReset(int time)
    {
        yield return new WaitForSeconds(time);
        Ball._damage = 5;
    }
    */
}
