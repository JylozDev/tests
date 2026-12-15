namespace Game.Global.UI.SideMenu.Dialog.Input.Handlers;

public class KeyboardMouseSideMenuDialogInputHandler : IInputHandler
{
	private readonly IScreenModel _dialogModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly CommunityReferenceDescription _communityReferenceDescription; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x28

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public KeyboardMouseSideMenuDialogInputHandler(KeyboardSideMenuDialogView sideMenuDialogView, GlobalModel globalModel, InputActions inputActions, LocalizedString playerUidCopiedLocalizedString, CommunityReferenceDescription communityReferenceDescription, GlobalScreenContent globalScreenContent) { }

	private void CloseSideMenuDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void JoinDiscord() { }

}

