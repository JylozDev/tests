namespace Game.Battle.EntityModel.SafeDoor;

public class SafeDoorTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public SafeDoorTargetActions <>4__this; //Field offset: 0x10
		public UnavailableTargetActionsKeys unavailableKeys; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	private readonly SafeDoorModel _safeDoorModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x28
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TargetAction <SetDrill>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <RemoveDrill>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly UnavailableTargetAction <HasNoDrill>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly UnavailableTargetAction <HasCargo>k__BackingField; //Field offset: 0x58

	public UnavailableTargetAction HasCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnavailableTargetAction HasNoDrill
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction RemoveDrill
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction SetDrill
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SafeDoorTargetActions(SafeDoorModel safeDoorModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent, BattleInputModel battleInputModel, BecomeRobberNotificationModel becomeRobberNotificationModel, IBattleEntitiesModel battleEntitiesModel) { }

	[CompilerGenerated]
	public UnavailableTargetAction get_HasCargo() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_HasNoDrill() { }

	[CompilerGenerated]
	public TargetAction get_RemoveDrill() { }

	[CompilerGenerated]
	public TargetAction get_SetDrill() { }

	private void RemoveDrillAvailable() { }

	private void SetDrillAvailable() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableWithRobberNotification(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

