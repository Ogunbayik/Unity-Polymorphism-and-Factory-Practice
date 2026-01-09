using NUnit.Framework;
using Zenject;
using UnityEngine;

[TestFixture]
public class BulletSystemTest : ZenjectUnitTestFixture
{
    [SetUp]
    public override void Setup()
    {
        base.Setup();

        SignalBusInstaller.Install(Container);
        Container.DeclareSignal<GameSignal.EnemyHitSignal>();

        Container.BindMemoryPool<Bullet, Bullet.Pool>()
            .WithInitialSize(5)
            .FromMethod(ctx =>
            {
                // 1. Yeni bir obje yarat
                var go = new GameObject("TestBullet");

                // 2. Eksik olan Rigidbody'yi EKLE! (Hatanýn çözümü burasý)
                var rb = go.AddComponent<Rigidbody>();
                rb.useGravity = false; // Testte aþaðý düþmesin (Opsiyonel)
                var bullet = go.AddComponent<Bullet>();

                Container.Inject(bullet);
                return bullet;
            });
    }

    [Test]
    public void Test_Bullet_Fire_Signal()
    {
        var pool = Container.Resolve<Bullet.Pool>();

        bool signalRecieved = false;
        int recieveDamage = 0;

        var signalBus = Container.Resolve<SignalBus>();
        signalBus.Subscribe<GameSignal.EnemyHitSignal>(x =>
        {
            signalRecieved = true;
            recieveDamage = x.Damage;
        });

        var bullet = pool.Spawn(Vector3.zero, 10f, 50, pool);

        Assert.IsTrue(bullet.gameObject.activeSelf);

        bullet.HitEnemy();

        Assert.IsTrue(signalRecieved, "Not a signal");
        Assert.IsFalse(bullet.gameObject.activeSelf, "Bullet is not back to pool");
    }

    [Test]
    public void Test_Pool_Size_Management()
    {
        var pool = Container.Resolve<Bullet.Pool>();

        Assert.AreEqual(5, pool.NumInactive);

        var bullet = pool.Spawn(Vector3.zero, 0, 0, pool);

        Assert.AreEqual(4, pool.NumInactive);
        Assert.AreEqual(1, pool.NumActive);

        bullet.ReturnToPool();

        Assert.AreEqual(5, pool.NumInactive);
    }

}
