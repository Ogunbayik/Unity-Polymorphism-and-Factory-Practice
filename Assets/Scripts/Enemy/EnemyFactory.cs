using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory 
{
    private ElfEnemy.Factory _elfFactory;
    private OrcEnemy.Factory _orcFactory;

    public EnemyFactory(ElfEnemy.Factory elfFactory, OrcEnemy.Factory orcFactory)
    {
        _elfFactory = elfFactory;
        _orcFactory = orcFactory;
    }

    public EnemyBase Create(EnemyType type, EnemyDataSO dataSO, IAttackStrategy attackStrategy)
    {
        switch(type)
        {
            case EnemyType.Elf:
                return _elfFactory.Create(dataSO, attackStrategy);
            case EnemyType.Orc:
                return _orcFactory.Create(dataSO, attackStrategy);
            default:
                throw new System.Exception($"Don't have {type} of enemy");
        }
    }
}
