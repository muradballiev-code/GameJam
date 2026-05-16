using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Border : MonoBehaviour
{
    [SerializeField]
    private CinemachineVirtualCamera[] _cameraPriority;

    private Player _player;

    private void Awake()
    {
        _player = FindFirstObjectByType<Player>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
                if (_cameraPriority[0].Priority > _cameraPriority[1].Priority)
                {
                    _cameraPriority[0].Priority = 0;
                    _cameraPriority[0].Follow = null;

                    _cameraPriority[1].Follow = _player.transform;
                    _cameraPriority[1].Priority = 15;
            }
                else
                {
                    _cameraPriority[0].Priority = 15;
                    _cameraPriority[0].Follow = _player.transform;

                    _cameraPriority[1].Follow = null;
                    _cameraPriority[1].Priority = 0;
            }
            
            /*

            if (_cameraPriority[0].isActiveAndEnabled)
            {
                _cameraPriority[0].gameObject.SetActive(false);
                _cameraPriority[0].Follow = null;

                _cameraPriority[1].gameObject.SetActive(true);
                _cameraPriority[1].Follow = _player.transform;
                ;
            }
            else if (_cameraPriority[1].isActiveAndEnabled)
            {
                _cameraPriority[1].gameObject.SetActive(false);
                _cameraPriority[1].Follow = null;


                _cameraPriority[0].gameObject.SetActive(true);
                _cameraPriority[0].Follow = _player.transform;
            }
            */
        }
    }
}
