using System;
using System.Collections.Generic;

namespace GameKit.Events
{
    // 순수 C# 사건 버스. 사건 타입마다 핸들러 목록을 갖고, 구독은 토큰(IDisposable)으로 해제한다.
    // Core 계층(UnityEngine 없음)이 생성자로 받아 쓰고, EventManager는 이것을 감싼다
    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> m_handlers = new Dictionary<Type, List<Delegate>>();

        public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
        {
            if (!m_handlers.TryGetValue(typeof(TEvent), out List<Delegate> list))
            {
                list = new List<Delegate>();
                m_handlers[typeof(TEvent)] = list;
            }

            list.Add(handler);
            return new Subscription(list, handler);
        }

        public void Publish<TEvent>(TEvent evt)
        {
            if (!m_handlers.TryGetValue(typeof(TEvent), out List<Delegate> list))
            {
                return;
            }

            // 핸들러 안에서 구독·해제가 일어나도 순회가 깨지지 않도록 스냅샷을 돈다
            Delegate[] snapshot = list.ToArray();

            for (int i = 0; i < snapshot.Length; i++)
            {
                ((Action<TEvent>)snapshot[i]).Invoke(evt);
            }
        }

        public void Clear()
        {
            m_handlers.Clear();
        }

        private sealed class Subscription : IDisposable
        {
            private readonly Delegate m_handler;
            private List<Delegate> m_list;

            public Subscription(List<Delegate> list, Delegate handler)
            {
                m_list = list;
                m_handler = handler;
            }

            public void Dispose()
            {
                m_list?.Remove(m_handler);
                m_list = null;
            }
        }
    }
}
