using UnityEngine;
using Zenject;

public class FactoryInstaller : MonoInstaller
{
    [SerializeField] private GameObject _orcPrefab;
    [SerializeField] private GameObject _elfPrefab;

    public override void InstallBindings()
    {
        Container.Bind<IAttackStrategy>().To<MeleeAttack>().AsSingle();
        Container.Decorate<IAttackStrategy>().With<AttackAudioDecoretor>();

        Container.BindFactory<EnemyDataSO,IAttackStrategy, OrcEnemy, OrcEnemy.Factory>()
            .FromComponentInNewPrefab(_orcPrefab);
        Container.BindFactory<EnemyDataSO,IAttackStrategy, ElfEnemy, ElfEnemy.Factory>()
            .FromComponentInNewPrefab(_elfPrefab);


        Container.Bind<EnemyFactory>().AsSingle().NonLazy();
    }
}