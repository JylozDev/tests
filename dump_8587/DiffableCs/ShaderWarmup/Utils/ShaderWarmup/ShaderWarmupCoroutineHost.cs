namespace Utils.ShaderWarmup;

public class ShaderWarmupCoroutineHost : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Guard>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerator routine; //Field offset: 0x20
		public ShaderWarmupCoroutineHost <>4__this; //Field offset: 0x28
		private Stack<IEnumerator> <stack>5__2; //Field offset: 0x30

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
		public <Guard>d__9(int <>1__state) { }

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
	private Action Destroyed; //Field offset: 0x20
	[CompilerGenerated]
	private Action Failed; //Field offset: 0x28

	public event Action Destroyed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action Failed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public ShaderWarmupCoroutineHost() { }

	[CompilerGenerated]
	public void add_Destroyed(Action value) { }

	[CompilerGenerated]
	public void add_Failed(Action value) { }

	public static ShaderWarmupCoroutineHost Create(string name) { }

	public void Dispose() { }

	[IteratorStateMachine(typeof(<Guard>d__9))]
	private IEnumerator Guard(IEnumerator routine) { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_Destroyed(Action value) { }

	[CompilerGenerated]
	public void remove_Failed(Action value) { }

	public void Run(IEnumerator routine) { }

	private static void Unwind(Stack<IEnumerator> stack) { }

}

