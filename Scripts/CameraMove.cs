using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{

        public Transform _player;
        private float _offset = -5f;

        private Vector3 _offsetZ = new Vector3(0, 0, -5f);


        private void LateUpdate()
        {
            Vector3 offsetZ = _player.position;
            offsetZ.z = _offset;

            //Vector3 smoothPosition = Vector3.Lerp(transform.position, offsetZ, 0.5f * Time.deltaTime);
            //transform.position = smoothPosition;

            transform.position = Vector3.Lerp(transform.position, offsetZ, 0.5f * Time.deltaTime);

            //transform.position = offsetZ;
            //transform.position = _player.position + _offsetZ;
            //transform.position = _player.position + new Vector3(0, 0, _offset);

            //transform.position = _player.position + offsetZ;

            //transform.position = new Vector3(_player.position.x, _player.position.y, _offset); //-- Не работает 
            //transform.position = new Vector3(_player.position.x, _player.position.y, _player.position.x + _offset); //-- Не работает 
            //transform.position = new Vector3(_player.position.x, _player.position.y, _player.position.x * _offset); //-- Не работает 
        }
    
}
