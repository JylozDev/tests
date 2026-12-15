namespace Models.Data.Party;

public class BattlePartyMemberData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <X>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Y>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Z>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <RySector>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <EntityId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Health>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Armor>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<InventoryItemDescription> <EquipArmorItem>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<PlayerRoleDescription> <PublicRoleDescription>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <HideObjectEntityId>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ArrestTs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<ArrestStateDescription> <ArrestState>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <InterruptArrestingTs>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<PartyReadyCheckStatusDescription> <ReadyCheckStatus>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <KnockoutEndTs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<KnockoutPhaseDescription> <KnockoutPhase>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ReviveEndTs>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<VehicleSeatSlotDescription> <InVehicleSeatSlot>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<VehicleTypeDescription> <InVehicleType>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <InVehicleEntityId>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasMark>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <MarkX>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <MarkY>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <MarkZ>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveData<PingMarkTypeDescription> <PingMarkType>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <PingMarkX>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <PingMarkY>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <PingMarkZ>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PingMarkTs>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveData<CharacterControllerStateDescription> <CharacterControllerState>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SurrenderTs>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ImmuneEndTs>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <HoldingCellReleaseTs>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsCopRewardBoxEmpty>k__BackingField; //Field offset: 0x130

	public IPrimitiveData<Int32> Armor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ArrestStateDescription> ArrestState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ArrestTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CharacterControllerStateDescription> CharacterControllerState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<InventoryItemDescription> EquipArmorItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> HasMark
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> Health
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> HideObjectEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> HoldingCellReleaseTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ImmuneEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> InterruptArrestingTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> InVehicleEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<VehicleSeatSlotDescription> InVehicleSeatSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<VehicleTypeDescription> InVehicleType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsCopRewardBoxEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> KnockoutEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<KnockoutPhaseDescription> KnockoutPhase
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> MarkX
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> MarkY
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> MarkZ
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> PingMarkTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PingMarkTypeDescription> PingMarkType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> PingMarkX
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> PingMarkY
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> PingMarkZ
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<PlayerRoleDescription> PublicRoleDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<PartyReadyCheckStatusDescription> ReadyCheckStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ReviveEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> RySector
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> SurrenderTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> X
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Y
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Z
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePartyMemberData(IPrimitiveData<Int32> x, IPrimitiveData<Int32> y, IPrimitiveData<Int32> z, IPrimitiveData<Int32> rySector, IPrimitiveData<Int32> health, IPrimitiveData<Int32> armor, IPrimitiveData<InventoryItemDescription> equipArmorItem, IPrimitiveData<PlayerRoleDescription> publicRoleDescription, IPrimitiveData<Int32> hideObjectEntityId, IPrimitiveData<Int64> arrestTs, IPrimitiveData<ArrestStateDescription> arrestState, IPrimitiveData<Int64> interruptArrestingTs, IPrimitiveData<PartyReadyCheckStatusDescription> readyCheckStatus, IPrimitiveData<Int64> knockoutEndTs, IPrimitiveData<KnockoutPhaseDescription> knockoutPhase, IPrimitiveData<Int64> reviveEndTs, IPrimitiveData<VehicleSeatSlotDescription> inVehicleSeatSlot, IPrimitiveData<Int32> inVehicleEntityId, IPrimitiveData<Boolean> hasMark, IPrimitiveData<Single> markX, IPrimitiveData<Single> markY, IPrimitiveData<Single> markZ, IPrimitiveData<PingMarkTypeDescription> pingMarkType, IPrimitiveData<Single> pingMarkX, IPrimitiveData<Single> pingMarkY, IPrimitiveData<Single> pingMarkZ, IPrimitiveData<Int64> pingMarkTs, IPrimitiveData<VehicleTypeDescription> inVehicleType, IPrimitiveData<CharacterControllerStateDescription> characterControllerState, IPrimitiveData<Int64> surrenderTs, IPrimitiveData<Int64> immuneEndTs, IPrimitiveData<Int64> holdingCellReleaseTs, IPrimitiveData<Boolean> isCopRewardBoxEmpty) { }

	public BattlePartyMemberData(IPrimitiveData<Int32> x, IPrimitiveData<Int32> y, IPrimitiveData<Int32> z, IPrimitiveData<Int32> rySector, LocationDescription locationDescription, LocationBoundsModel locationBoundsModel) { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Armor() { }

	[CompilerGenerated]
	public IPrimitiveData<ArrestStateDescription> get_ArrestState() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ArrestTs() { }

	[CompilerGenerated]
	public IPrimitiveData<CharacterControllerStateDescription> get_CharacterControllerState() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_EntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<InventoryItemDescription> get_EquipArmorItem() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasMark() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Health() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_HideObjectEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_HoldingCellReleaseTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ImmuneEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_InterruptArrestingTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_InVehicleEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<VehicleSeatSlotDescription> get_InVehicleSeatSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<VehicleTypeDescription> get_InVehicleType() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsCopRewardBoxEmpty() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_KnockoutEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<KnockoutPhaseDescription> get_KnockoutPhase() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_MarkX() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_MarkY() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_MarkZ() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PingMarkTs() { }

	[CompilerGenerated]
	public IPrimitiveData<PingMarkTypeDescription> get_PingMarkType() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_PingMarkX() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_PingMarkY() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_PingMarkZ() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<PlayerRoleDescription> get_PublicRoleDescription() { }

	[CompilerGenerated]
	public IPrimitiveData<PartyReadyCheckStatusDescription> get_ReadyCheckStatus() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ReviveEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_RySector() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SurrenderTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_X() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Y() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Z() { }

}

