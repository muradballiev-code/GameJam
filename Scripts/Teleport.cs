using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    [SerializeField]
    private Transform _targetPoint;

    [SerializeField]
    private Transform _newTargetPoint;

    private bool _canTeleport = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_canTeleport) return;
        if (other.CompareTag("Enemy"))
        {
            other.transform.position = _targetPoint.position;

            Enemy enemy = other.gameObject.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.SetNewTarget(_newTargetPoint);
            }

            StartCoroutine(Cooldown());
        }
    }

    private IEnumerator Cooldown()
    {
        _canTeleport = false;
        yield return new WaitForSeconds(0.3f);
        _canTeleport = true;
    } 
}
