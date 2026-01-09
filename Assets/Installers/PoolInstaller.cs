using UnityEngine;
using Zenject;

public class PoolInstaller : MonoInstaller
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private int _poolSize;
    public override void InstallBindings()
    {
        Container.BindMemoryPool<Bullet, Bullet.Pool>()
            .WithInitialSize(_poolSize)
            .FromComponentInNewPrefab(_bulletPrefab)
            .UnderTransformGroup("Bullets");
            
    }
}