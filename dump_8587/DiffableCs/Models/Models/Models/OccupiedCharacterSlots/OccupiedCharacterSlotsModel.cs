namespace Models.Models.OccupiedCharacterSlots;

public class OccupiedCharacterSlotsModel : ICharacterSlotsModel
{
	private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel; //Field offset: 0x10
	private readonly Dictionary<Int32, BattleCharacterSlotModel> _slotByEntityId; //Field offset: 0x18
	private readonly Dictionary<Int64, BattleCharacterSlotModel> _slotByPublicId; //Field offset: 0x20
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x28

	public private override int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public OccupiedCharacterSlotsModel(BattleCharacterSlotsModel battleCharacterSlotsModel) { }

	[CompilerGenerated]
	public override int get_Count() { }

	public BattleCharacterSlotModel Occupy(BattleCharacterSlotDescription slot, int entityId, long publicId) { }

	public BattleCharacterSlotDescription Release(int entityId) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

	public override bool TryGetEntityIdByPublicId(long publicId, out int entityId) { }

	public override bool TryGetPublicIdByEntityId(int entityId, out long publicId) { }

	public override bool TryGetSlotByEntityId(int entityId, out BattleCharacterSlotModel model) { }

	public override bool TryGetSlotByPublicId(long publicId, out BattleCharacterSlotModel model) { }

}

