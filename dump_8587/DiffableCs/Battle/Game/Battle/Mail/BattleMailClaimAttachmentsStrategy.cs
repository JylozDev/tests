namespace Game.Battle.Mail;

public class BattleMailClaimAttachmentsStrategy : IMailClaimAttachmentsStrategy
{
	private readonly BattleModeDescription _battleMode; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IInventoryModel _inventory; //Field offset: 0x20
	private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel; //Field offset: 0x28
	private readonly IEquipSlotsModel _equipSlotsModel; //Field offset: 0x30
	private readonly IPocketsModel _pocketsModel; //Field offset: 0x38
	private readonly HashSet<InventorySlotDescription> _claimedSlots; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Count"})]
	private readonly Dictionary<InventorySlotDescription, ValueTuple`2<InventoryItemDescription, Int32>> _reservedInventorySlots; //Field offset: 0x48
	private readonly List<MailClaimItemAttachmentCommand> _commandsBuffer; //Field offset: 0x50
	private readonly PickupLootResult _pickupLootResult; //Field offset: 0x58
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Count"})]
	private readonly Dictionary<PocketSlotDescription, ValueTuple`2<InventoryItemDescription, Int32>> _reservedPocketSlots; //Field offset: 0x60
	private readonly HashSet<Int32> _reservedEquipSlots; //Field offset: 0x68
	private readonly List<IEquipSlotModel> _equipSlotModels; //Field offset: 0x70
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Count"})]
	private readonly ValueTuple<InventoryItemDescription, Int32>[] _wasPockets; //Field offset: 0x78
	private ulong _wasOccupiedEquipSlots; //Field offset: 0x80

	public BattleMailClaimAttachmentsStrategy(BattleModeDescription battleMode, IBattleEntitiesModel battleEntitiesModel, IInventoryModel inventory, ChangedSlotsInventoryModel changedSlotsInventoryModel, IEquipSlotsModel equipSlotsModel, IPocketsModel pocketsModel) { }

	public override bool BuildCommands(MailModel mail, out IReadOnlyList<MailClaimItemAttachmentCommand>& commands) { }

	public override bool CanClaimAttachmentsHere() { }

	public override bool CanClaimAttachmentsNow() { }

	private bool FillCommands(InventoryItemDescription item, int amount, bool isCash, int itemIndex) { }

	private ValueTuple<InventoryItemDescription, Int32> GetPocketState(int index) { }

	public override bool InventoryChanged() { }

	private bool TryClaimFootprint(InventoryItemDescription item, int anchorIndex) { }

	private bool TryFindPocketSlot(InventoryItemDescription item, int amount, out PocketSlotDescription slotDescription, out int refilledAmount) { }

	private bool UpdateEquipSlots() { }

	private bool UpdatePockets() { }

}

