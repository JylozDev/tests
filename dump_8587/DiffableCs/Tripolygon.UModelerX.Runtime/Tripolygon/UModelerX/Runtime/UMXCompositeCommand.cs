namespace Tripolygon.UModelerX.Runtime;

public abstract class UMXCompositeCommand : UMXModelerCommandBase, ICommandGroup
{
	[CompilerGenerated]
	private sealed class <Tripolygon-UModelerX-Runtime-ICommandGroup-get_Commands>d__12 : IEnumerable<ICommand>, IEnumerable, IEnumerator<ICommand>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ICommand <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public UMXCompositeCommand <>4__this; //Field offset: 0x28
		private Enumerator<ICommand> <>7__wrap1; //Field offset: 0x30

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
		public <Tripolygon-UModelerX-Runtime-ICommandGroup-get_Commands>d__12(int <>1__state) { }

		private void <>m__Finally1() { }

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
	private List<ICommand> commandList; //Field offset: 0x58

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 384
	}

	protected List<ICommand> CommandList
	{
		 get { } //Length: 5
	}

	private override IEnumerable<ICommand> Tripolygon.UModelerX.Runtime.ICommandGroup.Commands
	{
		[IteratorStateMachine(typeof(<Tripolygon-UModelerX-Runtime-ICommandGroup-get_Commands>d__12))]
		private get { } //Length: 113
	}

	public UMXCompositeCommand() { }

	public virtual void EnqueueLateEdMeshBuilding() { }

	protected void ExecuteAndAddCommand(ICommand command) { }

	protected abstract void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	protected List<ICommand> get_CommandList() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[IteratorStateMachine(typeof(<Tripolygon-UModelerX-Runtime-ICommandGroup-get_Commands>d__12))]
	private override IEnumerable<ICommand> Tripolygon.UModelerX.Runtime.ICommandGroup.get_Commands() { }

}

