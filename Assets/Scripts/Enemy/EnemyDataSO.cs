using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/EnemyData")]
public class EnemyDataSO : ScriptableObject
{
    [Header("Data Settings")]
    [SerializeField] private float _movementSpeed;
    [SerializeField] private int _maximumHealth;


    public float MovementSpeed => _movementSpeed;
    public int MaximumHealth => _maximumHealth;
}
