namespace Utils.TweenAnimation;

public class TweenSequence : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <PlayCoroutine>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TweenSequence <>4__this; //Field offset: 0x20
		private int <currentIndex>5__2; //Field offset: 0x28
		private TweenGroup <playingTween>5__3; //Field offset: 0x30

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
		public <PlayCoroutine>d__10(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <PlayImmediatelyCoroutine>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TweenSequence <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public <PlayImmediatelyCoroutine>d__12(int <>1__state) { }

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

	[CompilerGenerated]
	[SerializeField]
	private bool <AutoKill>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private bool _autoPlay; //Field offset: 0x21
	[SerializeField]
	private List<TweenGroup> _tweens; //Field offset: 0x28
	private int _current; //Field offset: 0x30
	private Coroutine _coroutine; //Field offset: 0x38

	public private bool AutoKill
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TweenSequence() { }

	[CompilerGenerated]
	public bool get_AutoKill() { }

	public bool IsPlaying() { }

	private void OnEnable() { }

	public void Play() { }

	[IteratorStateMachine(typeof(<PlayCoroutine>d__10))]
	private IEnumerator PlayCoroutine() { }

	public void PlayImmediately() { }

	[IteratorStateMachine(typeof(<PlayImmediatelyCoroutine>d__12))]
	private IEnumerator PlayImmediatelyCoroutine() { }

	public void ResetAnimation() { }

	[CompilerGenerated]
	private void set_AutoKill(bool value) { }

	public void Stop() { }

}

