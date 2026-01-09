using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class TurretController : MonoBehaviour
{
    private Bullet.Pool _bulletPool;

    [SerializeField] private Transform _attackPosition;
    [SerializeField] private float _bulletSpeed;
    [SerializeField] private int _bulletDamage;
    [Inject]
    public void Construct(Bullet.Pool bulletPool) => _bulletPool = bulletPool;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            _bulletPool.Spawn(_attackPosition.position,_bulletSpeed,_bulletDamage, _bulletPool);
    }
}
