namespace Tripolygon.UModelerX.Runtime;

internal sealed class UMXCommandTransaction : UMXCommand, ICommandTransaction, ICommandGroup, ICommandPrefabModels
{
	private List<ICommand> commandList; //Field offset: 0x30
	[SerializeReference]
	private ICommand[] commands; //Field offset: 0x38
	private bool isDisposed; //Field offset: 0x40

	private IList<ICommand> CommandList
	{
		private get { } //Length: 174
	}

	public override bool IsModified
	{
		 get { } //Length: 67
	}

	private override IEnumerable<ICommand> Tripolygon.UModelerX.Runtime.ICommandGroup.Commands
	{
		private get { } //Length: 7
	}

	public UMXCommandTransaction() { }

	public void Add(ICommand command) { }

	public override void Commit() { }

	public bool Contains(ICommand command) { }

	public void Dispose() { }

	private IList<ICommand> get_CommandList() { }

	public override bool get_IsModified() { }

	protected virtual void OnBeforeSerialize() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public override void Rollback() { }

	private override IEnumerable<ICommand> Tripolygon.UModelerX.Runtime.ICommandGroup.get_Commands() { }

	private override Int32[] Tripolygon.UModelerX.Runtime.ICommandPrefabModels.GetPrefabModelers() { }

}

