using Cortex.Mediator.Notifications;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Model.Events;

namespace GeoTab.FleetManagement.Platform.u20241d428.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}