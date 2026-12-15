namespace Game.Battle.Entities.Door;

public class BuilderDoorWithBlindsTargetActions
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly BuilderDoorEntityModel _entityModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly int _windowBlindsEntityId; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x38
	[CompilerGenerated]
	private readonly List<ITargetActionItem> <Variants>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IMultiTargetAction <Action>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <OpenDoorAction>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <CloseDoorAction>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <RepairDoorAction>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <OpenBuilderAction>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <OpenBlindsAction>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <CloseBlindsAction>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetActionWithNotificationItem <BreachAction>k__BackingField; //Field offset: 0x80

	public IMultiTargetAction Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem BreachAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetActionWithNotificationItem CloseBlindsAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem CloseDoorAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem OpenBlindsAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem OpenBuilderAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem OpenDoorAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetActionWithNotificationItem RepairDoorAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<ITargetActionItem> Variants
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderDoorWithBlindsTargetActions(DoorViewDescriptions doorViewDescriptions, BuilderDoorTargetActions builderDoorTargetActions, BuilderDoorEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, WindowBlindsModel windowBlindsModel) { }

	private void BreachDoor() { }

	private void CloseBlinds() { }

	private void CloseDoor() { }

	[CompilerGenerated]
	public IMultiTargetAction get_Action() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_BreachAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_CloseBlindsAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_CloseDoorAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_OpenBlindsAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_OpenBuilderAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_OpenDoorAction() { }

	[CompilerGenerated]
	public TargetActionWithNotificationItem get_RepairDoorAction() { }

	[CompilerGenerated]
	public List<ITargetActionItem> get_Variants() { }

	private void OpenBlinds() { }

	private void OpenBuilder() { }

	private void OpenCloseUnavailable(LocalizedString localizedString, PersonalNotificationActionIds id = 0) { }

	private void OpenDoor() { }

	private void RepairDoor() { }

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id = 0) { }

}

