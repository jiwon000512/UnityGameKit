using System;
using NUnit.Framework;
using GameKit.Events;

namespace GameKit.Tests
{
    public sealed class EventBusTests
    {
        private readonly struct Ping
        {
            public readonly int Value;

            public Ping(int value)
            {
                Value = value;
            }
        }

        private readonly struct Other
        {
        }

        [Test]
        public void Publish_ReachesSubscribersOfThatTypeOnly()
        {
            EventBus bus = new EventBus();
            int sum = 0;
            int others = 0;
            bus.Subscribe<Ping>(e => sum += e.Value);
            bus.Subscribe<Ping>(e => sum += e.Value * 10);
            bus.Subscribe<Other>(_ => others++);

            bus.Publish(new Ping(3));

            Assert.That(sum, Is.EqualTo(33));
            Assert.That(others, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_StopsDelivery()
        {
            EventBus bus = new EventBus();
            int count = 0;
            IDisposable token = bus.Subscribe<Ping>(_ => count++);

            bus.Publish(new Ping(1));
            token.Dispose();
            bus.Publish(new Ping(1));

            Assert.That(count, Is.EqualTo(1));
        }

        [Test]
        public void Publish_WithoutSubscribers_DoesNothing()
        {
            Assert.DoesNotThrow(() => new EventBus().Publish(new Ping(1)));
        }

        // 핸들러 안에서 해제·구독해도 이번 발행은 스냅샷대로 돈다
        [Test]
        public void HandlerMayUnsubscribeAndSubscribeDuringPublish()
        {
            EventBus bus = new EventBus();
            int first = 0;
            int late = 0;
            IDisposable token = null;
            token = bus.Subscribe<Ping>(_ =>
            {
                first++;
                token.Dispose();
                bus.Subscribe<Ping>(_ => late++);
            });

            bus.Publish(new Ping(1));
            bus.Publish(new Ping(1));

            Assert.That(first, Is.EqualTo(1));
            Assert.That(late, Is.EqualTo(1));
        }
    }
}
