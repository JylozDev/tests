namespace Game.Battle.ParticleEffect;

public class ParticleEffectViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__13 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public ParticleEffectViewDescription <>4__this; //Field offset: 0x28

		private override ILoadedContent System.Collections.Generic.IEnumerator<Content.ContentWrappers.ILoadedContent>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetContentToLoad>d__13(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ILoadedContent> System.Collections.Generic.IEnumerable<Content.ContentWrappers.ILoadedContent>.GetEnumerator() { }

		[DebuggerHidden]
		private override ILoadedContent System.Collections.Generic.IEnumerator<Content.ContentWrappers.ILoadedContent>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ParticleEffectDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _particleEffect; //Field offset: 0x18
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleEffectAnimationView> <ParticleEffect>k__BackingField; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<ParticleEffectDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleEffectAnimationView> ParticleEffect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ParticleEffectViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ParticleEffectDescription> get_Identified() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleEffectAnimationView> get_ParticleEffect() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__13))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ParticleEffectDescription> value) { }

	[CompilerGenerated]
	private void set_ParticleEffect(PooledLoadedComponentContent<ParticleEffectAnimationView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

