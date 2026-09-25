using System;
using GameKit.Singleton;

namespace GameKit.Events
{
    // 사건 버스 파사드. 실제 구독·발행은 순수 C# EventBus가 하고, Game 계층이 Bus를 꺼내 Core에 생성자로 넘긴다
    public sealed class EventManager : MonoSingleton<EventManager>
    {
        public EventBus Bus { get; } = new EventBus();

        public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
        {
            return Bus.Subscribe(handler);
        }

        public void Publish<TEvent>(TEvent evt)
        {
            Bus.Publish(evt);
        }

        public void Clear()
        {
            Bus.Clear();
        }
    }
}
