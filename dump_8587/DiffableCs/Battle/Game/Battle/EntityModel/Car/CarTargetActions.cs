namespace Game.Battle.EntityModel.Car;

public class CarTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public CarTargetActions <>4__this; //Field offset: 0x10
		public LocalizationKeys localizationKeys; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	private const float SoundCooldown = 0,5; //Field offset: 0x0
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly CarEntityModel _carEntityModel; //Field offset: 0x18
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x20
	private readonly GameObject _carSoundEmitter; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly Event _attemptToOpenClosedDoor; //Field offset: 0x38
	private float _cooldownTs; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <Enter>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ITargetAction <EnterPoliceCarUnavailable>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnavailableInteraction>k__BackingField; //Field offset: 0x58

	public TargetAction Enter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction EnterPoliceCarUnavailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnavailableTargetAction UnavailableInteraction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarTargetActions(BattleInputModel battleInputModel, CarEntityModel carEntityModel, CarViewDescriptions carViewDescriptions, TargetPriorityViewDescription targetPriorityViewDescription, InventoryDialogModel inventoryDialogModel, GameObject carSoundEmitter, LocalizationKeys localizationKeys, PersonalNotificationModel personalNotificationModel) { }

	private void EnterCar() { }

	[CompilerGenerated]
	public TargetAction get_Enter() { }

	[CompilerGenerated]
	public ITargetAction get_EnterPoliceCarUnavailable() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnavailableInteraction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

