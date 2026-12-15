namespace Game.Battle.PlayerContextMenu.InputHandlers;

public class TouchPlayerContextMenuInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public IScreenModel playerContextMenuModel; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x10

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public TouchPlayerContextMenuInputHandler(IScreenModel playerContextMenuModel, TouchPlayerContextMenuView playerContextMenuView, PlayerContextMenuActions playerContextMenuActions, SectorInputModel sectorInputModel) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

