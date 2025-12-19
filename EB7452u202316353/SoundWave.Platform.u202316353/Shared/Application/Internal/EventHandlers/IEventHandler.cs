using Cortex.Mediator.Notifications;
using SoundWave.Platform.u202316353.Shared.Domain.Model.Events;

namespace SoundWave.Platform.u202316353.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
    
}