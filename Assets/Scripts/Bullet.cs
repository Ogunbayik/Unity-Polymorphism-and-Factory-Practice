using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Bullet : MonoBehaviour, IPoolable<Vector3,float,int,IMemoryPool>
{
    private SignalBus _signalBus;
    private IMemoryPool _pool;

    private int _bulletDamage;
    private float _movementSpeed;
    private Rigidbody _rb;

    [Inject]
    public void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
        _rb = GetComponent<Rigidbody>();
    }

    public void OnSpawned(Vector3 spawnPos,float speed,int damage,IMemoryPool pool)
    {
        _pool = pool;
        _rb.velocity = Vector3.zero;
        _movementSpeed = speed;
        _bulletDamage = damage;
        transform.position = spawnPos;

        _rb.velocity = transform.forward * speed;
    }
    public void OnDespawned()
    {
        _pool = null;
    }

    public void ReturnToPool()
    {
        _pool.Despawn(this);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
            HitEnemy();
    }
    public void HitEnemy()
    {
        ReturnToPool();
        _signalBus.Fire(new GameSignal.EnemyHitSignal(_bulletDamage));
    }

    public class Pool : MonoPoolableMemoryPool<Vector3,float,int, IMemoryPool, Bullet> { }

}
