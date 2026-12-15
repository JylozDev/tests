namespace Game.Battle.EntityModel.Door;

public class BuilderDoorTargetActions
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly BuilderDoorEntityModel _entityModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetAction <Close>k__BackingField; //Field offset: 0x38

	public TargetAction Close
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderDoorTargetActions(DoorViewDescriptions doorViewDescriptions, BuilderDoorEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, TargetActionPriority priority) { }

	private void CloseDoor() { }

	[CompilerGenerated]
	public TargetAction get_Close() { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	private void OpenDoor() { }

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = 0) { }

}

