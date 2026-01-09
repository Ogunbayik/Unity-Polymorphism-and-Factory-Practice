using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameSignal 
{

    public class EnemyHitSignal {
        public int Damage { get; }

        public EnemyHitSignal(int damage) => Damage = damage;
    }
}
