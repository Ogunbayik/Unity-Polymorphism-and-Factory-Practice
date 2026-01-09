using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    private EnemyFactory _enemyFactory;
    private IAttackStrategy _attackStrategy;

    [SerializeField] private EnemyDataSO _orcDataSO;
    [SerializeField] private EnemyDataSO _elfDataSO;

    [Inject]
    public void Construct(EnemyFactory enemyFactory, IAttackStrategy attackStrategy)
    {
        _enemyFactory = enemyFactory;
        _attackStrategy = attackStrategy;
    }
    void Start()
    {
        //var orc = _enemyFactory.Create(EnemyType.Orc, _orcDataSO, _attackStrategy);
        //orc.Attack();

    }

}
