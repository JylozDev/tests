namespace ContentEditor.Character.CharacterAnimatorSimulation;

public class WalkForwardCharacterAnimatorSimulationBehavior : CharacterAnimatorSimulationBehavior
{
	[CompilerGenerated]
	private sealed class <Execute>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CharacterAnimatorSimulationController controller; //Field offset: 0x20
		public WalkForwardCharacterAnimatorSimulationBehavior <>4__this; //Field offset: 0x28
		private Animator <animator>5__2; //Field offset: 0x30
		private float <elapsed>5__3; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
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
		public <Execute>d__11(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly int MoveSpeed; //Field offset: 0x0
	private static readonly int VelocityX; //Field offset: 0x4
	private static readonly int VelocityY; //Field offset: 0x8
	private static readonly int MovementInputActive; //Field offset: 0xC
	private static readonly int StartStopMode; //Field offset: 0x10
	private static readonly int Grounded; //Field offset: 0x14
	[SerializeField]
	private string _behaviorName; //Field offset: 0x20
	[SerializeField]
	private float _duration; //Field offset: 0x28
	[SerializeField]
	private float _animationSpeed; //Field offset: 0x2C

	public virtual string BehaviorName
	{
		 get { } //Length: 5
	}

	private static WalkForwardCharacterAnimatorSimulationBehavior() { }

	public WalkForwardCharacterAnimatorSimulationBehavior() { }

	[IteratorStateMachine(typeof(<Execute>d__11))]
	public virtual IEnumerator Execute(CharacterAnimatorSimulationController controller) { }

	public virtual string get_BehaviorName() { }

}

