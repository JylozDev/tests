namespace Game.Battle.EntityModel.Player;

public class PlayerAimNotificationUpdater : IUpdater
{
	private enum AimNotification : int
	{
		None = 0,
		NoAmmo = 1,
		WeaponIsBroken = 2,
		VestIsBroken = 3,
	}

	private readonly SelectedQuickSlotModel _selectedQuickSlot; //Field offset: 0x10
	private readonly IEquipAmmoModel _equipAmmo; //Field offset: 0x18
	private readonly IEquipSlotsModel _equipSlots; //Field offset: 0x20
	private readonly QuickSlotSelectProgressModel _quickSlotSelectProgress; //Field offset: 0x28
	private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel; //Field offset: 0x30
	private readonly SelectedItemModel _selectedItemModel; //Field offset: 0x38
	private readonly HealthModel _health; //Field offset: 0x40
	private readonly IPocketsModel _pocketsModel; //Field offset: 0x48
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x50
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x58
	private AimNotification _aimNotification; //Field offset: 0x60
	private QuickSlotDescription _selectedSlot; //Field offset: 0x68

	public PlayerAimNotificationUpdater(SelectedQuickSlotModel selectedQuickSlot, IEquipAmmoModel equipAmmo, IEquipSlotsModel equipSlots, QuickSlotSelectProgressModel quickSlotSelectProgress, GroupsInventoryItemsModel groupsInventoryItemsModel, SelectedItemModel selectedItemModel, HealthModel health, IPocketsModel pocketsModel, PersonalNotificationModel personalNotificationModel, NotificationKeys notificationKeys) { }

	private AimNotification GetAimNotification() { }

	public override void Update() { }

}

