namespace Game.Global.SoundEmit;

public class SoundEmitter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Event soundEvent; //Field offset: 0x10
		public SoundEmitterView contentValue; //Field offset: 0x18
		public IDisposableContent<SoundEmitterView> disposableContent; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <InterruptPost>b__0() { }

	}

	private readonly IComponentInstantiateContent<SoundEmitterView> _content; //Field offset: 0x10
	private readonly EventCallback _onEventEnded; //Field offset: 0x18

	public SoundEmitter(IComponentInstantiateContent<SoundEmitterView> content) { }

	public void InterruptPost(Event soundEvent, Vector3 position, IRegisterDisposable registerDisposable) { }

	private static void OnEventEnded(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info) { }

	public void Post(Event soundEvent, Transform parentTransform, Switch soundSwitch = null) { }

	public void Post(Event soundEvent, Vector3 position, Switch soundSwitch = null, Vector3 forward = null) { }

}

