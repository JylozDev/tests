namespace Game.Global;

public class SwitchRealmDialogModel : ScreenModel
{
	public bool IsRequestingSearchRealm; //Field offset: 0x18
	public RefreshRequested RefreshRequested; //Field offset: 0x1C
	public bool IsRequestingRefreshRealms; //Field offset: 0x20
	public ShowResultMode ShowResultMode; //Field offset: 0x24
	public bool IsFriendsOnly; //Field offset: 0x28
	public RealmTypeDescription RealmType; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InputModel <ScheduleTooltipInputModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly SwitchRealmFriendsTooltipModel <FriendsTooltip>k__BackingField; //Field offset: 0x40

	public SwitchRealmFriendsTooltipModel FriendsTooltip
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InputModel ScheduleTooltipInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SwitchRealmDialogModel() { }

	[CompilerGenerated]
	public SwitchRealmFriendsTooltipModel get_FriendsTooltip() { }

	[CompilerGenerated]
	public InputModel get_ScheduleTooltipInputModel() { }

}

