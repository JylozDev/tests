//Type is in global namespace

public class WwiseEventReference : WwiseObjectReference
{
	[CompilerGenerated]
	private struct <CompleteLoadBank>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int timeoutms; //Field offset: 0x20
		public WwiseEventReference <>4__this; //Field offset: 0x28
		private TaskAwaiter<Task> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CompleteLoadBankInternal>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WwiseEventReference <>4__this; //Field offset: 0x20
		private YieldAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadAutoBankAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WwiseEventReference <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <UnloadAutoBank>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WwiseEventReference <>4__this; //Field offset: 0x20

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
		public <UnloadAutoBank>d__18(int <>1__state) { }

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

	[AkShowOnly]
	[SerializeField]
	public WwiseAddressableSoundBank AutoBank; //Field offset: 0x30
	public bool IsInUserDefinedSoundBank; //Field offset: 0x38
	private uint m_BankID; //Field offset: 0x3C
	public bool IsAutoBankLoaded; //Field offset: 0x40

	private AkBankTypeEnum BankType
	{
		private get { } //Length: 87
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public WwiseEventReference() { }

	[AsyncStateMachine(typeof(<CompleteLoadBank>d__10))]
	public Task CompleteLoadBank(int timeoutms = 5000) { }

	[AsyncStateMachine(typeof(<CompleteLoadBankInternal>d__9))]
	private Task CompleteLoadBankInternal() { }

	private void EnableSequence() { }

	private AkBankTypeEnum get_BankType() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public void LoadAutoBank() { }

	[AsyncStateMachine(typeof(<LoadAutoBankAsync>d__11))]
	public Task LoadAutoBankAsync() { }

	public void OnAutoBankLoaded() { }

	public void OnDisable() { }

	private void OnEnable() { }

	protected void PostLoadAutoBank(uint bankId) { }

	public void ReloadAutoBank() { }

	[IteratorStateMachine(typeof(<UnloadAutoBank>d__18))]
	public IEnumerator UnloadAutoBank() { }

	public void UnloadAutoBankOnSoundEngineTermination() { }

}

