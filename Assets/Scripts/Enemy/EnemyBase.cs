using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public abstract class EnemyBase : MonoBehaviour
{
    protected EnemyDataSO _data;

    protected IAttackStrategy _attackStrategy;

    protected float _movementSpeed;
    protected int _health;

    [Inject]
    public void Construct(EnemyDataSO data, IAttackStrategy attackStrategy)
    {
        _data = data;
        _movementSpeed = data.MovementSpeed;
        _health = data.MaximumHealth;
        _attackStrategy = attackStrategy;
    }

    private void Start() => Initialize();
    public virtual void Initialize() => Debug.Log($"{gameObject.name} is Spawned.. {gameObject.name} HP: {_health} and SPEED: {_movementSpeed}");

    public void Attack() => _attackStrategy.Attack(gameObject.name);
}

public enum EnemyType { Orc, Elf }
