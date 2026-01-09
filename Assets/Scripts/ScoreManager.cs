using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ScoreManager : IInitializable, IDisposable
{
    private SignalBus _signalBus;


    public ScoreManager(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }
    public void Initialize() => _signalBus.Subscribe<GameSignal.EnemyHitSignal>(OnEnemyHitSignal);
    
    public void Dispose() => _signalBus.Unsubscribe<GameSignal.EnemyHitSignal>(OnEnemyHitSignal);

    public void OnEnemyHitSignal(GameSignal.EnemyHitSignal signal) => Debug.Log($"Enemy is hitted! Damage {signal.Damage}");
}
