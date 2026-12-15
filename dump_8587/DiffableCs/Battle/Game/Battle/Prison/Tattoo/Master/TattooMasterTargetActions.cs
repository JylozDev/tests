namespace Game.Battle.Prison.Tattoo.Master;

public class TattooMasterTargetActions
{
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly LocationTattooUnlockDescription _tattooUnlockDescription; //Field offset: 0x28
	private readonly TattooMasterView _view; //Field offset: 0x30
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x38
	private readonly LocalizedString _targetName; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <TattooAction>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <TalkAction>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly TargetAction <RenameAction>k__BackingField; //Field offset: 0x58

	public TargetAction RenameAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction TalkAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction TattooAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TattooMasterTargetActions(GlobalModel globalModel, BattleModel battleModel, ClientCodexModel clientCodexModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, LocationTattooUnlockDescription tattooUnlockDescription, TattooMasterView view) { }

	[CompilerGenerated]
	private void <OpenDialogAction>g__ShowDialog|17_0() { }

	[CompilerGenerated]
	public TargetAction get_RenameAction() { }

	[CompilerGenerated]
	public TargetAction get_TalkAction() { }

	[CompilerGenerated]
	public TargetAction get_TattooAction() { }

	private void OpenDialogAction() { }

	private void OpenRenameDialog() { }

	private void Talk() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id) { }

}

