using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class OrcEnemy : EnemyBase
{

    public class Factory : PlaceholderFactory<EnemyDataSO,IAttackStrategy, OrcEnemy> { }
}
