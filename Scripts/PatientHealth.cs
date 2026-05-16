using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PatientHealth : MonoBehaviour
{
    [SerializeField]
    private Image _healthBar;
    private RectTransform _sizeHealthBar;

    public bool isDamageGo = false; //
    public bool isHealGo = true;
    private bool _startToGetDamage = true;

    public int takedamage = 0;
    private float _health = 100;
    private int _addHeal = 0;

    [SerializeField]
    private float _maxHealth;
    private float _maxHealthBar;

    void Start()
    {
        _maxHealth = _health;

        _sizeHealthBar = _healthBar.GetComponent<RectTransform>();
        _maxHealthBar = _sizeHealthBar.rect.width;
    }
    public void IncreaseHealth()
    {
        if (this._health + _addHeal > _maxHealth)//if heal is more that it has to;
        {

            this._health += _maxHealth - this._health;
            _sizeHealthBar.sizeDelta = new Vector2(_addHeal, _sizeHealthBar.rect.height);
        }
        else
        {
            _sizeHealthBar.sizeDelta += new UnityEngine.Vector2(_maxHealthBar / (_maxHealth / _addHeal), 0);
            this._health += _addHeal;
        }
    }

    public void DecreaseHealth()
    {
        if (_health > 0)
        {
            _health -= takedamage;
            _sizeHealthBar.sizeDelta -= new Vector2(_maxHealthBar / (_maxHealth / takedamage), 0);
            Debug.Log("Getdamage");
        }
        else if (_health <= 0)
        {
            _health = 0;
            _sizeHealthBar.sizeDelta = new Vector2(0, 0);
        }
    }


    void Update()
    {
        Debug.Log(isDamageGo);

        if (isDamageGo && _startToGetDamage)
        {
            DecreaseHealth();
            _startToGetDamage = false;

            StartCoroutine(DelayDamage());
        }

        if (isHealGo)
        {
            IncreaseHealth();
            isHealGo = !isHealGo;
        }


    }
    IEnumerator DelayDamage()
    {
        yield return new WaitForSeconds(2);
        _startToGetDamage = true;
    }
}
