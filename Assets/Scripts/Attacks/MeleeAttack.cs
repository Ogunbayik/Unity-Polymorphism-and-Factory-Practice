using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeAttack : IAttackStrategy
{
    public void Attack(string enemyName) => Debug.Log($"{enemyName} is using sword");
}

