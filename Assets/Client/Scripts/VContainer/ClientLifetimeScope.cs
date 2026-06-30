using System.Globalization;
using Client;
using Client.FileManager;
using Client.Leaderboard;
using Client.Managers;
using Severex;
using Severex.Tools;
using Severex.VContainer;
using Severex.Windows;
using SeverexLifeOpsModule;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class ClientLifetimeScope : GameLifetimeScope
{
    [SerializeField] private BattlesConfig _battleConfigPrefab;
    [SerializeField] private EmbeddedPath _embeddedPath;
    
    protected override void Configure(IContainerBuilder builder)
    {
        base.Configure(builder);
        
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        builder.RegisterInstance(_battleConfigPrefab);
        builder.RegisterInstance(_embeddedPath);
        builder.RegisterComponentOnNewGameObject<GameManager>(Lifetime.Singleton, "GameManager")
            .DontDestroyOnLoad();
        builder.Register<AppData>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        builder.Register<ShopContainer>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        builder.Register<LivesController>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        builder.Register<CategoriesManager>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        builder.Register<LeaderboardManager>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        builder.Register<LocalNotificationManager>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();;
        builder.Register<DayStreakManager>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        
#if LIFE_OPS
        var lifeopsPrefab = Resources.Load<LifeOpsManager>("LifeOpsManager");
        builder.RegisterComponentInNewPrefab<LifeOpsManager>(lifeopsPrefab, Lifetime.Singleton)
            .DontDestroyOnLoad();
#endif

    }
}