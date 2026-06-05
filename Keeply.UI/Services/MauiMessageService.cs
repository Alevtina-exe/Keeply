using CommunityToolkit.Mvvm.Messaging;
using Keeply.Core.Interfaces.Services;

namespace Keeply.UI.Services
{
    public class MauiMessageService : IMessageService
    {
        public void Send<T>(T message) where T : class
            => WeakReferenceMessenger.Default.Send(message);

        public void Subscribe<T>(object recipient, Action<T> action) where T : class
            => WeakReferenceMessenger.Default.Register<T>(recipient, (r, m) => action(m));

        public void Unsubscribe<T>(object recipient) where T : class
            => WeakReferenceMessenger.Default.Unregister<T>(recipient);
    }
}