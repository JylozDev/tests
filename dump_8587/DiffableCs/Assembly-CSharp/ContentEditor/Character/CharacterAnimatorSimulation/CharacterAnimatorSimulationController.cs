namespace ContentEditor.Character.CharacterAnimatorSimulation;

public class CharacterAnimatorSimulationController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <RunBehaviorRoutine>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CharacterAnimatorSimulationBehavior behavior; //Field offset: 0x20
		public CharacterAnimatorSimulationController <>4__this; //Field offset: 0x28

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
		public <RunBehaviorRoutine>d__14(int <>1__state) { }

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

	[SerializeField]
	private Animator _animator; //Field offset: 0x20
	[SerializeField]
	private Transform _characterTransform; //Field offset: 0x28
	private CharacterAnimatorSimulationBehavior[] _behaviors; //Field offset: 0x30
	private Coroutine _activeSimulation; //Field offset: 0x38

	public Animator Animator
	{
		 get { } //Length: 5
	}

	public CharacterAnimatorSimulationBehavior[] Behaviors
	{
		 get { } //Length: 5
	}

	public Transform CharacterTransform
	{
		 get { } //Length: 5
	}

	public CharacterAnimatorSimulationController() { }

	private void Awake() { }

	public void CollectBehaviors() { }

	public Animator get_Animator() { }

	public CharacterAnimatorSimulationBehavior[] get_Behaviors() { }

	public Transform get_CharacterTransform() { }

	public void RunBehavior(CharacterAnimatorSimulationBehavior behavior) { }

	[IteratorStateMachine(typeof(<RunBehaviorRoutine>d__14))]
	private IEnumerator RunBehaviorRoutine(CharacterAnimatorSimulationBehavior behavior) { }

	public void StopActiveSimulation() { }

}

