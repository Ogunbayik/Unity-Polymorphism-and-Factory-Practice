using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangeAttack : IAttackStrategy
{
    public void Attack(string enemyName) => Debug.Log($"{enemyName} is using bow");
}
