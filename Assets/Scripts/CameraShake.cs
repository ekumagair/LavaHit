using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Transform _cameraParent;
    private float _shakeAmount;
    private float _shakeTimer;

    void Start()
    {
        _cameraParent = transform.parent;
    }

    void LateUpdate()
    {
        CheckEffect();
    }

    public void ShakeCamera(float duration, float amount)
    {
        if (_shakeTimer <= 0 || amount >= _shakeAmount)
        {
            _shakeTimer = duration;
            _shakeAmount = amount;
        }
    }

    void CheckEffect()
    {
        if (_shakeTimer > 0)
        {
            transform.position = _cameraParent.position + Random.insideUnitSphere * _shakeAmount;
            _shakeTimer -= Time.deltaTime;
        }
        if (_shakeTimer < 0)
        {
            _shakeTimer = 0f;
        }
        if (_shakeTimer == 0)
        {
            transform.position = _cameraParent.position;
        }
    }
}
