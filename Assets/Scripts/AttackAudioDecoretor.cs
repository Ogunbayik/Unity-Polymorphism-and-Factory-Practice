using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackAudioDecoretor : IAttackStrategy
{
    private readonly IAttackStrategy _baseStrategy;

    public AttackAudioDecoretor(IAttackStrategy baseStrategy) => _baseStrategy = baseStrategy;

    public void Attack(string enemyName)
    {
        _baseStrategy.Attack(enemyName);

        Debug.Log("[AUDIO] Effect is playing");
    }

}
