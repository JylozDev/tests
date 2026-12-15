namespace Game.Global.PoliceReinforcementInvitePopup;

public class PoliceReinforcementInvitePopupInputUpdater : IInputHandler
{
	private readonly PoliceReinforcementInvitePopupModel _popupModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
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

	public PoliceReinforcementInvitePopupInputUpdater(PoliceReinforcementInvitePopupModel popupModel, PoliceReinforcementInvitePopupView popupView, InputActions inputActions, GlobalUISoundModel uiSoundModel) { }

	private void Accept() { }

	private void Decline() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

