namespace Game.Battle.EntityModel.Player;

public class PlayerClientModel : CharacterClientModel
{
	[CompilerGenerated]
	private readonly EquipItemMoveContext[] <EquipContexts>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly PocketItemMoveContext[] <PocketsContexts>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly InventoryItemMoveContext[] <InventoryContexts>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly PlayerShotsModel <PlayerShotsModel>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly HitMarkerModel <HitMarkerModel>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly PredictHitsModel <PredictHitsModel>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly PlayerTurningModel <PlayerTurningModel>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly PopupDamageModel <PopupDamageModel>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly ReceivedDamageModel <ReceivedDamageModel>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly BusySlotsModel <BusySlotsModel>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly BlockedSlotsModel <BlockedSlotsModel>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly BlockedSlotsModel <BuyBlockedSlotsModel>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly BlockedSlotsModel <LockedTraderItemByLocationTier>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly BlockedSlotsModel <LockedTraderItemByVendorTree>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly NewAvailableItemsModel <NewAvailableItemsByVendor>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly BlockedEntitiesModel <BlockedEntitiesModel>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly InventoryProgressItemModel <InventoryProgressItemModel>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly InventoryIntention <InventoryIntention>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly LootItemSoundModel <LootItemSoundModel>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly GroupsInventoryItemsModel <GroupsInventoryItemsModel>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly ChangedSlotsInventoryModel <ChangedSlotsInventoryModel>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly DamageArmorModel <DamageArmorModel>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly PlayerInVehicleModel <PlayerInVehicleModel>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly RequestModel<String> <LastSpawnPlotVehicleRequest>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly InventoryShadowAreaModel <InventoryShadowAreaModel>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly MapTransformModel <MapVehicleTransformModel>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly PlayerSurrenderArrestModel <PlayerSurrenderArrestModel>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly PlayerForceKnockoutEndModel <PlayerForceKnockoutEndModel>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly PlayerDelayInputVehicleLeaveModel <PlayerDelayInputVehicleLeaveModel>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly KillOtherCharacterModel <KillOtherCharacterModel>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly PlayerCameraModel <CameraModel>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly UseItemModel <UseItemModel>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly UseReloadWeapon <UseReloadWeapon>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly UsePlate <UsePlateRule>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly SingleUseItem <SingleUseItemRule>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly UseItemsRule <UseItemsRule>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly DirtyCashIncomeModel <DirtyCashIncomeModel>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly PlayerCameraTypeModel <PlayerCameraTypeModel>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private float <AccelerationWeightSpeed>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly CharacterInSmokescreenModel <CharacterInSmokescreenModel>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private bool <IsInsideClanBattleFlagZone>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly SkinCenterModel <SkinCenterModel>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private bool <IsTeleported>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly HitsCacheModel <HitsCacheModel>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly ClientCooldownModel <KinematicUseCooldownModel>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly ClientImmunePopupModel <ImmunePopupModel>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly DesiredYawModel <DesiredYawModel>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly AutoLootAfterBreakColliderModel <AutoLootAfterBreak>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly RecoilModel <RecoilModel>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly PlayerFakeSpreadModel <FakeSpreadModel>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly PlayerInsidePlotModel <PlayerInsidePlotModel>k__BackingField; //Field offset: 0x2B8
	public bool IsActualData; //Field offset: 0x2C0

	public float AccelerationWeightSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public AutoLootAfterBreakColliderModel AutoLootAfterBreak
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BlockedEntitiesModel BlockedEntitiesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BlockedSlotsModel BlockedSlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BusySlotsModel BusySlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BlockedSlotsModel BuyBlockedSlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerCameraModel CameraModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChangedSlotsInventoryModel ChangedSlotsInventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterInSmokescreenModel CharacterInSmokescreenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DamageArmorModel DamageArmorModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DesiredYawModel DesiredYawModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirtyCashIncomeModel DirtyCashIncomeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EquipItemMoveContext[] EquipContexts
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerFakeSpreadModel FakeSpreadModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GroupsInventoryItemsModel GroupsInventoryItemsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HitMarkerModel HitMarkerModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HitsCacheModel HitsCacheModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClientImmunePopupModel ImmunePopupModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryItemMoveContext[] InventoryContexts
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryIntention InventoryIntention
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryProgressItemModel InventoryProgressItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryShadowAreaModel InventoryShadowAreaModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsInsideClanBattleFlagZone
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsTeleported
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public KillOtherCharacterModel KillOtherCharacterModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClientCooldownModel KinematicUseCooldownModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<String> LastSpawnPlotVehicleRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BlockedSlotsModel LockedTraderItemByLocationTier
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BlockedSlotsModel LockedTraderItemByVendorTree
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LootItemSoundModel LootItemSoundModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MapTransformModel MapVehicleTransformModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NewAvailableItemsModel NewAvailableItemsByVendor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerCameraTypeModel PlayerCameraTypeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerDelayInputVehicleLeaveModel PlayerDelayInputVehicleLeaveModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerForceKnockoutEndModel PlayerForceKnockoutEndModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerInsidePlotModel PlayerInsidePlotModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerInVehicleModel PlayerInVehicleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerShotsModel PlayerShotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerSurrenderArrestModel PlayerSurrenderArrestModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerTurningModel PlayerTurningModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PocketItemMoveContext[] PocketsContexts
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PopupDamageModel PopupDamageModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PredictHitsModel PredictHitsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReceivedDamageModel ReceivedDamageModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RecoilModel RecoilModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SingleUseItem SingleUseItemRule
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinCenterModel SkinCenterModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UseItemModel UseItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UseItemsRule UseItemsRule
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UsePlate UsePlateRule
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UseReloadWeapon UseReloadWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerClientModel(GlobalModel globalModel, BattleCharacterModel model, long publicId, SettlementBonusModel settlementBonusModel, LocationDescription locationDescription, InventoryModels inventoryModels, WorldEntitiesModel worldEntitiesModel, ISetNow now, DirtyCashModel laptopDirtyCashModel) { }

	[CompilerGenerated]
	public float get_AccelerationWeightSpeed() { }

	[CompilerGenerated]
	public AutoLootAfterBreakColliderModel get_AutoLootAfterBreak() { }

	[CompilerGenerated]
	public BlockedEntitiesModel get_BlockedEntitiesModel() { }

	[CompilerGenerated]
	public BlockedSlotsModel get_BlockedSlotsModel() { }

	[CompilerGenerated]
	public BusySlotsModel get_BusySlotsModel() { }

	[CompilerGenerated]
	public BlockedSlotsModel get_BuyBlockedSlotsModel() { }

	[CompilerGenerated]
	public PlayerCameraModel get_CameraModel() { }

	[CompilerGenerated]
	public ChangedSlotsInventoryModel get_ChangedSlotsInventoryModel() { }

	[CompilerGenerated]
	public CharacterInSmokescreenModel get_CharacterInSmokescreenModel() { }

	[CompilerGenerated]
	public DamageArmorModel get_DamageArmorModel() { }

	[CompilerGenerated]
	public DesiredYawModel get_DesiredYawModel() { }

	[CompilerGenerated]
	public DirtyCashIncomeModel get_DirtyCashIncomeModel() { }

	[CompilerGenerated]
	public EquipItemMoveContext[] get_EquipContexts() { }

	[CompilerGenerated]
	public PlayerFakeSpreadModel get_FakeSpreadModel() { }

	[CompilerGenerated]
	public GroupsInventoryItemsModel get_GroupsInventoryItemsModel() { }

	[CompilerGenerated]
	public HitMarkerModel get_HitMarkerModel() { }

	[CompilerGenerated]
	public HitsCacheModel get_HitsCacheModel() { }

	[CompilerGenerated]
	public ClientImmunePopupModel get_ImmunePopupModel() { }

	[CompilerGenerated]
	public InventoryItemMoveContext[] get_InventoryContexts() { }

	[CompilerGenerated]
	public InventoryIntention get_InventoryIntention() { }

	[CompilerGenerated]
	public InventoryProgressItemModel get_InventoryProgressItemModel() { }

	[CompilerGenerated]
	public InventoryShadowAreaModel get_InventoryShadowAreaModel() { }

	[CompilerGenerated]
	public bool get_IsInsideClanBattleFlagZone() { }

	[CompilerGenerated]
	public bool get_IsTeleported() { }

	[CompilerGenerated]
	public KillOtherCharacterModel get_KillOtherCharacterModel() { }

	[CompilerGenerated]
	public ClientCooldownModel get_KinematicUseCooldownModel() { }

	[CompilerGenerated]
	public RequestModel<String> get_LastSpawnPlotVehicleRequest() { }

	[CompilerGenerated]
	public BlockedSlotsModel get_LockedTraderItemByLocationTier() { }

	[CompilerGenerated]
	public BlockedSlotsModel get_LockedTraderItemByVendorTree() { }

	[CompilerGenerated]
	public LootItemSoundModel get_LootItemSoundModel() { }

	[CompilerGenerated]
	public MapTransformModel get_MapVehicleTransformModel() { }

	[CompilerGenerated]
	public NewAvailableItemsModel get_NewAvailableItemsByVendor() { }

	[CompilerGenerated]
	public PlayerCameraTypeModel get_PlayerCameraTypeModel() { }

	[CompilerGenerated]
	public PlayerDelayInputVehicleLeaveModel get_PlayerDelayInputVehicleLeaveModel() { }

	[CompilerGenerated]
	public PlayerForceKnockoutEndModel get_PlayerForceKnockoutEndModel() { }

	[CompilerGenerated]
	public PlayerInsidePlotModel get_PlayerInsidePlotModel() { }

	[CompilerGenerated]
	public PlayerInVehicleModel get_PlayerInVehicleModel() { }

	[CompilerGenerated]
	public PlayerShotsModel get_PlayerShotsModel() { }

	[CompilerGenerated]
	public PlayerSurrenderArrestModel get_PlayerSurrenderArrestModel() { }

	[CompilerGenerated]
	public PlayerTurningModel get_PlayerTurningModel() { }

	[CompilerGenerated]
	public PocketItemMoveContext[] get_PocketsContexts() { }

	[CompilerGenerated]
	public PopupDamageModel get_PopupDamageModel() { }

	[CompilerGenerated]
	public PredictHitsModel get_PredictHitsModel() { }

	[CompilerGenerated]
	public ReceivedDamageModel get_ReceivedDamageModel() { }

	[CompilerGenerated]
	public RecoilModel get_RecoilModel() { }

	[CompilerGenerated]
	public SingleUseItem get_SingleUseItemRule() { }

	[CompilerGenerated]
	public SkinCenterModel get_SkinCenterModel() { }

	[CompilerGenerated]
	public UseItemModel get_UseItemModel() { }

	[CompilerGenerated]
	public UseItemsRule get_UseItemsRule() { }

	[CompilerGenerated]
	public UsePlate get_UsePlateRule() { }

	[CompilerGenerated]
	public UseReloadWeapon get_UseReloadWeapon() { }

	[CompilerGenerated]
	public void set_AccelerationWeightSpeed(float value) { }

	[CompilerGenerated]
	public void set_IsInsideClanBattleFlagZone(bool value) { }

	[CompilerGenerated]
	public void set_IsTeleported(bool value) { }

}

