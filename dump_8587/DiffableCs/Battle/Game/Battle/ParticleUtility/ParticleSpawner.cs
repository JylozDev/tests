namespace Game.Battle.ParticleUtility;

public class ParticleSpawner : MonoBehaviour
{
	[CompilerGenerated]
	private struct <InterruptAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ParticleSpawner <>4__this; //Field offset: 0x28
		public IDisposable disposable; //Field offset: 0x30
		public ParticleSystem particleSystem; //Field offset: 0x38
		public ParticleSystemStopBehavior stopBehavior; //Field offset: 0x40
		public CancellationTokenSource cancellationToken; //Field offset: 0x48
		private YieldAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PriorityQueue<ValueTuple`2<IDisposable, ParticleSystem>, Single> _playingParticles; //Field offset: 0x20
	private readonly List<ValueTuple`2<IDisposable, ParticleSystem>> _detachedParticles; //Field offset: 0x28
	private readonly List<CancellationTokenSource> _interruptCancellationTokenSources; //Field offset: 0x30
	private readonly HashSet<IDisposable> _currentParticles; //Field offset: 0x38

	public ParticleSpawner() { }

	public void Clear() { }

	public void DetachAndDisposeWhenDead(IDisposableContent<ParticleSystem> content, Transform parent) { }

	public void DetachAndDisposeWhenDead(IDisposable disposable, ParticleSystem particleSystem, Transform parent) { }

	public void Interrupt(IDisposable disposable, ParticleSystem particleSystem, ParticleSystemStopBehavior stopBehavior = 0) { }

	[AsyncStateMachine(typeof(<InterruptAsync>d__11))]
	private void InterruptAsync(IDisposable disposable, ParticleSystem particleSystem, ParticleSystemStopBehavior stopBehavior, CancellationTokenSource cancellationToken) { }

	public bool IsPlaying(IDisposable particleSystem) { }

	public void Play(IDisposableContent<ParticleSystem> content) { }

	public void Play(IDisposable disposable, ParticleSystem particleSystem) { }

	private void Update() { }

}

