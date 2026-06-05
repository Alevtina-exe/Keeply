namespace Keeply.Core.Interfaces.Services
{
    public interface IMessageService
    {
        void Send<T>(T message) where T : class;
        void Subscribe<T>(object recipient, Action<T> action) where T : class;
        void Unsubscribe<T>(object recipient) where T : class;
    }
}