using NUnit.Framework;
using Zenject;
using UnityEngine;

[TestFixture]
public class DecoratorTests : ZenjectUnitTestFixture
{
    // Override ekledik, artýk base.Setup() çalýþacak ve Container oluþacak.
    [SetUp]
    public override void Setup()
    {
        base.Setup();
    }

    [Test]
    public void Test_Decorator_Is_Applied_Automatically()
    {
        // 1. Install
        Container.Bind<IAttackStrategy>().To<MeleeAttack>().AsSingle();

        // Decorator'ý baðlýyoruz
        Container.Decorate<IAttackStrategy>().With<AttackAudioDecoretor>();

        // 2. Resolve
        var strategy = Container.Resolve<IAttackStrategy>();

        // 3. Assert (Doðrulama)
        Assert.IsInstanceOf<AttackAudioDecoretor>(strategy);

        Debug.Log("--- Test Baþarýlý! ---");
        strategy.Attack("TestEnemy");
    }
}
