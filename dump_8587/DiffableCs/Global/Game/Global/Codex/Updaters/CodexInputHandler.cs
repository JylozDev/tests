namespace Game.Global.Codex.Updaters;

public class CodexInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public GlobalModel globalModel; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly CodexDialogModel _model; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x20

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public CodexInputHandler(GlobalModel globalModel, CodexDialogModel model, CodexDialogView view, ClickableItemsModel<CodexDescription> clickableItemsModel, ClickableItemsModel<CodexBuffsDescription> clickableBuffsItemsModel, BattleActions actions) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnExitButtonClicked() { }

	private void OnSelectCodexBuffPage(CodexBuffsDescription codex) { }

	private void OnSelectCodexEntry(CodexDescription codex) { }

}

