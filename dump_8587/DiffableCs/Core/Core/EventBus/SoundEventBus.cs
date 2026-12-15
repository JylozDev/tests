namespace Core.EventBus;

public class SoundEventBus
{
	private class Subscription : IDisposable
	{
		private readonly SoundEventBus _eventBus; //Field offset: 0x0
		private readonly Action<T> _handler; //Field offset: 0x0

		public Subscription`1(SoundEventBus eventBus, Action<T> handler) { }

		public override void Dispose() { }

	}

	private static SoundEventBus _instance; //Field offset: 0x0
	private readonly Dictionary<Type, List`1<Delegate>> _subscribers; //Field offset: 0x10

	public static SoundEventBus Instance
	{
		 get { } //Length: 241
	}

	public SoundEventBus() { }

	public static SoundEventBus get_Instance() { }

	public void SendEvent(T eventMessage) { }

	public IDisposable Subscribe(Action<T> handler) { }

	private void Unsubscribe(Action<T> handler) { }

}

