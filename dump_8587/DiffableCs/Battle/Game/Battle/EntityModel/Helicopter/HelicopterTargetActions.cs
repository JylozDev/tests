namespace Game.Battle.EntityModel.Helicopter;

public class HelicopterTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public HelicopterTargetActions <>4__this; //Field offset: 0x10
		public LocalizationKeys localizationKeys; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	private const float _soundCooldown = 0,5; //Field offset: 0x0
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly int _entityId; //Field offset: 0x18
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly Event _attemptToOpenClosedDoor; //Field offset: 0x38
	private float _cooldownTs; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <Enter>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ITargetAction <EnterHelicopterUnavailable>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly UnavailableTargetAction <UnavailableInteraction>k__BackingField; //Field offset: 0x58

	public TargetAction Enter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction EnterHelicopterUnavailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnavailableTargetAction UnavailableInteraction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterTargetActions(BattleInputModel battleInputModel, HelicopterModel helicopterModel, LocalizationKeys localizationKeys, InventoryDialogModel inventoryDialogModel, PersonalNotificationModel personalNotificationModel, TargetPriorityViewDescription targetPriorityViewDescription, HelicopterViewDescriptions helicopterViewDescriptions, GameObject soundEmitter) { }

	private void EnterHelicopter() { }

	[CompilerGenerated]
	public TargetAction get_Enter() { }

	[CompilerGenerated]
	public ITargetAction get_EnterHelicopterUnavailable() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_UnavailableInteraction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

