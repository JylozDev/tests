namespace ClientCore.CharacterSlotsModel;

[DefaultMember("Item")]
public class ClientCharacterSlotsModel : ICharacterSlotsModel
{
	private readonly Dictionary<Int64, BattleCharacterSlotModel> _slotByPublicId; //Field offset: 0x10
	private readonly Dictionary<Int32, BattleCharacterSlotModel> _slotByEntityId; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"EntityId", "PublicId"})]
	private readonly Dictionary<BattleCharacterSlotModel, ValueTuple`2<Int32, Int64>> _idsBySlots; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"EntityId", "PublicId"})]
	private readonly Dictionary<BattleCharacterSlotDescription, ValueTuple`2<Int32, Int64>> _idsBySlotDescription; //Field offset: 0x28
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x30

	public private override int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public BattleCharacterSlotModel Item
	{
		 get { } //Length: 81
	}

	public ClientCharacterSlotsModel() { }

	public void Add(BattleCharacterSlotModel slotModel) { }

	public bool ContainsSlot(BattleCharacterSlotModel slot) { }

	[CompilerGenerated]
	public override int get_Count() { }

	public BattleCharacterSlotModel get_Item(int id) { }

	public void Remove(BattleCharacterSlotModel slotModel) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

	public override bool TryGetEntityIdByPublicId(long publicId, out int entityId) { }

	public bool TryGetIdsBySlot(BattleCharacterSlotModel slot, out ValueTuple<Int32, Int64>& ids) { }

	public override bool TryGetPublicIdByEntityId(int entityId, out long publicId) { }

	public override bool TryGetSlotByEntityId(int entityId, out BattleCharacterSlotModel model) { }

	public override bool TryGetSlotByPublicId(long publicId, out BattleCharacterSlotModel model) { }

	public bool TryIdsBySlotDescription(BattleCharacterSlotDescription slot, out ValueTuple<Int32, Int64>& ids) { }

}

