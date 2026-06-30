using Client.Managers;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Severex.VContainer
{
    public class MainSceneLifetimeScope: LifetimeScope
    {
        [SerializeField] private AdditionalViewController _additionalViewController;
        [SerializeField] private MovableAdditionalItemController _movableAdditionalItemController;
        [SerializeField] private DevMenu _developController;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_additionalViewController).AsSelf();
            builder.RegisterInstance(_movableAdditionalItemController).AsSelf();
            builder.RegisterInstance(_developController).AsSelf();
            
            base.Configure(builder);
        }
    }
}