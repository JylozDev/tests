namespace Tripolygon.UModelerX.Runtime;

public class UMXCommandGroup : UMXCommand, ICommandGroup, ICommandPrefabModels
{
	[CompilerGenerated]
	private sealed class <Tripolygon-UModelerX-Runtime-ICommandGroup-get_Commands>d__11 : IEnumerable<ICommand>, IEnumerable, IEnumerator<ICommand>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ICommand <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public UMXCommandGroup <>4__this; //Field offset: 0x28
		private ICommand[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38

		private override ICommand System.Collections.Generic.IEnumerator<Tripolygon.UModelerX.Runtime.ICommand>.Current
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
		public <Tripolygon-UModelerX-Runtime-ICommandGroup-get_Commands>d__11(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ICommand> System.Collections.Generic.IEnumerable<Tripolygon.UModelerX.Runtime.ICommand>.GetEnumerator() { }

		[DebuggerHidden]
		private override ICommand System.Collections.Generic.IEnumerator<Tripolygon.UModelerX.Runtime.ICommand>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeReference]
	private ICommand[] commands; //Field offset: 0x30
	[SerializeField]
	private int executionCount; //Field offset: 0x38

	public ICommand[] Commands
	{
		 get { } //Length: 5
		 set { } //Length: 372
	}

	private override IEnumerable<ICommand> Tripolygon.UModelerX.Runtime.ICommandGroup.Commands
	{
		[IteratorStateMachine(typeof(<Tripolygon-UModelerX-Runtime-ICommandGroup-get_Commands>d__11))]
		private get { } //Length: 113
	}

	public UMXCommandGroup() { }

	public UMXCommandGroup(ICommand[] commands) { }

	public ICommand[] get_Commands() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public void set_Commands(ICommand[] value) { }

	[IteratorStateMachine(typeof(<Tripolygon-UModelerX-Runtime-ICommandGroup-get_Commands>d__11))]
	private override IEnumerable<ICommand> Tripolygon.UModelerX.Runtime.ICommandGroup.get_Commands() { }

	private override Int32[] Tripolygon.UModelerX.Runtime.ICommandPrefabModels.GetPrefabModelers() { }

}

