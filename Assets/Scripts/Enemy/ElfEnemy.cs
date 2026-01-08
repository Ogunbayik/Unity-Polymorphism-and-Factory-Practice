using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ElfEnemy : EnemyBase
{

    public class Factory : PlaceholderFactory<EnemyDataSO,IAttackStrategy,ElfEnemy> { }
}
