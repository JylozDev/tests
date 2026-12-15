namespace Game.Battle.Entities.BreakableEffect;

[CreateAssetMenu(fileName = "BreakableEffectDescription", menuName = "ScriptableObjects/BreakableEffects/BreakableEffectDescription")]
public class BreakableEffectViewDescription : ScriptableObject, IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__38 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public BreakableEffectViewDescription <>4__this; //Field offset: 0x28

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
		public <GetContentToLoad>d__38(int <>1__state) { }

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

	[SerializeField]
	private string _id; //Field offset: 0x18
	[SerializeField]
	private AssetReference _breakableVfx; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <BreakSound>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private AssetReference _animation; //Field offset: 0x30
	[SerializeField]
	private AssetReference _postAnimation; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private int <AnimationDestroyTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private BreakableEffectBreakByType <BreakableByMask>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private PooledLoadedComponentContent<CompositeBreakableAnimationView> <Animation>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private PooledLoadedComponentContent<CompositeBreakableAnimationView> <PostAnimation>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <BreakableVfx>k__BackingField; //Field offset: 0x58

	public private PooledLoadedComponentContent<CompositeBreakableAnimationView> Animation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int AnimationDestroyTime
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private BreakableEffectBreakByType BreakableByMask
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PooledLoadedComponentContent<ParticleSystem> BreakableVfx
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event BreakSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool HasAnimation
	{
		 get { } //Length: 69
	}

	public bool HasPostAnimation
	{
		 get { } //Length: 69
	}

	public bool HasVfx
	{
		 get { } //Length: 69
	}

	public override string Id
	{
		 get { } //Length: 5
	}

	public private PooledLoadedComponentContent<CompositeBreakableAnimationView> PostAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BreakableEffectViewDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CompositeBreakableAnimationView> get_Animation() { }

	[CompilerGenerated]
	public int get_AnimationDestroyTime() { }

	[CompilerGenerated]
	public BreakableEffectBreakByType get_BreakableByMask() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_BreakableVfx() { }

	[CompilerGenerated]
	public Event get_BreakSound() { }

	public bool get_HasAnimation() { }

	public bool get_HasPostAnimation() { }

	public bool get_HasVfx() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CompositeBreakableAnimationView> get_PostAnimation() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__38))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	[CompilerGenerated]
	private void set_Animation(PooledLoadedComponentContent<CompositeBreakableAnimationView> value) { }

	[CompilerGenerated]
	private void set_AnimationDestroyTime(int value) { }

	[CompilerGenerated]
	private void set_BreakableByMask(BreakableEffectBreakByType value) { }

	[CompilerGenerated]
	private void set_BreakableVfx(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_BreakSound(Event value) { }

	[CompilerGenerated]
	private void set_PostAnimation(PooledLoadedComponentContent<CompositeBreakableAnimationView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

