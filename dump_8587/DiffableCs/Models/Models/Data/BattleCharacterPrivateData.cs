namespace Models.Data;

public class BattleCharacterPrivateData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ThrowableItemTypeDescription, IPrimitiveData`1<Int64>> <>9__0_0; //Field offset: 0x8
		public static Func<UsableItemTypeDescription, IPrimitiveData`1<Int64>> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Int64> <.ctor>b__0_0(ThrowableItemTypeDescription _) { }

		internal IPrimitiveData<Int64> <.ctor>b__0_1(UsableItemTypeDescription _) { }

	}

	[CompilerGenerated]
	private readonly InventoryItemsData <InventoryItems>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly EquipSlotsDelaysData <EquipSlotsDelays>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <EquipIntentionAfterEquipDelay>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Health>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <IndexRollback>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly DamageData <DamageData>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SprintTransitionEndTs>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SprintCooldownEndTs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ReloadIntention>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <TargetAiming>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <Aiming>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <AimStateEndTs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <AimCooldownEndTs>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<AimStateDescription> <AimState>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<AimModeDescription> <AimMode>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <HitsMask>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <HitsTs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <NonLethalHitTs>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <Seed>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <WeaponSpread>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <CrouchIntention>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<QuickSlotDescription> <SelectedQuickSlot>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <CheatSprintEnabled>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <MovementInertiaDisabledByCheat>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <VehicleLeaveTs>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveData<ItemActionTypeDescription> <ContextMenuUseItemActionType>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<QuickSlotDescription> <ItemUseRememberedQuickSlot>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<InventorySlotDescription> <ItemUseTargetInventorySlot>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <InventoryUseItemTs>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<ItemActionTypeDescription> <ParamItemActionType>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveData<InventorySlotDescription> <ParamSourceInventorySlot>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<PocketSlotDescription> <ParamSourcePocketSlot>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<InventorySlotDescription> <ParamTargetInventorySlot>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveData<EquipSlotDescription> <ParamTargetEquipSlot>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly CopInfoData <CopInfo>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <HideObjectEntityId>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SurrenderCooldownTs>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <TeleportTs>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <InteractEntityId>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly IPrimitiveData<QuickSlotDescription> <LastQuickSlot>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsLastQuickSlotEmptyHands>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <FallDamageTrackActive>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <FallDamageTrackStartPositionY>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly ReferenceMapData<UsableItemTypeDescription, IPrimitiveData`1<Int64>> <UsableItemCooldown>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly ReferenceMapData<ThrowableItemTypeDescription, IPrimitiveData`1<Int64>> <ThrowableItemCooldown>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly ReferenceMapData<TimeEffectTypeDescription, TimeEffectData> <TimeEffects>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastBlindedStateStartTickIndex>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <MainMenuExitTs>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly IPrimitiveData<MainMenuExitReasonDescription> <MainMenuExitReason>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly CharacterControllerData <CharacterControllerData>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly BattleEntityIdData <CharacterControllerWaterZoneEntityIdByCollision>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly IPrimitiveData<DamageZoneEffectDescription> <DamageZoneEffect>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly TimestampData <StaminaDirectionChangeTs>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <StaminaDirectionChangeAmount>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <StaminaDecreaseDirection>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DetentionPoints>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <DetentionPointDecreaseTs>k__BackingField; //Field offset: 0x1E0

	public IPrimitiveData<Int64> AimCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> Aiming
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<AimModeDescription> AimMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<AimStateDescription> AimState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> AimStateEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterControllerData CharacterControllerData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleEntityIdData CharacterControllerWaterZoneEntityIdByCollision
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> CheatSprintEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ItemActionTypeDescription> ContextMenuUseItemActionType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CopInfoData CopInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> CrouchIntention
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DamageData DamageData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<DamageZoneEffectDescription> DamageZoneEffect
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> DetentionPointDecreaseTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> DetentionPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> EquipIntentionAfterEquipDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EquipSlotsDelaysData EquipSlotsDelays
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> FallDamageTrackActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> FallDamageTrackStartPositionY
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
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> HitsMask
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> HitsTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> IndexRollback
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> InteractEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryItemsData InventoryItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> InventoryUseItemTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsLastQuickSlotEmptyHands
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<QuickSlotDescription> ItemUseRememberedQuickSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<InventorySlotDescription> ItemUseTargetInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> LastBlindedStateStartTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<QuickSlotDescription> LastQuickSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<MainMenuExitReasonDescription> MainMenuExitReason
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> MainMenuExitTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> MovementInertiaDisabledByCheat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> NonLethalHitTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ItemActionTypeDescription> ParamItemActionType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<InventorySlotDescription> ParamSourceInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PocketSlotDescription> ParamSourcePocketSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<EquipSlotDescription> ParamTargetEquipSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<InventorySlotDescription> ParamTargetInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> ReloadIntention
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> Seed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<QuickSlotDescription> SelectedQuickSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SprintCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> SprintTransitionEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> StaminaDecreaseDirection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> StaminaDirectionChangeAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimestampData StaminaDirectionChangeTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SurrenderCooldownTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> TargetAiming
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> TeleportTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<ThrowableItemTypeDescription, IPrimitiveData`1<Int64>> ThrowableItemCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<TimeEffectTypeDescription, TimeEffectData> TimeEffects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<UsableItemTypeDescription, IPrimitiveData`1<Int64>> UsableItemCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> VehicleLeaveTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> WeaponSpread
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterPrivateData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_AimCooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_Aiming() { }

	[CompilerGenerated]
	public IPrimitiveData<AimModeDescription> get_AimMode() { }

	[CompilerGenerated]
	public IPrimitiveData<AimStateDescription> get_AimState() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_AimStateEndTs() { }

	[CompilerGenerated]
	public CharacterControllerData get_CharacterControllerData() { }

	[CompilerGenerated]
	public BattleEntityIdData get_CharacterControllerWaterZoneEntityIdByCollision() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_CheatSprintEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<ItemActionTypeDescription> get_ContextMenuUseItemActionType() { }

	[CompilerGenerated]
	public CopInfoData get_CopInfo() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_CrouchIntention() { }

	[CompilerGenerated]
	public DamageData get_DamageData() { }

	[CompilerGenerated]
	public IPrimitiveData<DamageZoneEffectDescription> get_DamageZoneEffect() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_DetentionPointDecreaseTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DetentionPoints() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_EquipIntentionAfterEquipDelay() { }

	[CompilerGenerated]
	public EquipSlotsDelaysData get_EquipSlotsDelays() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_FallDamageTrackActive() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_FallDamageTrackStartPositionY() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Health() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_HideObjectEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_HitsMask() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_HitsTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_IndexRollback() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_InteractEntityId() { }

	[CompilerGenerated]
	public InventoryItemsData get_InventoryItems() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_InventoryUseItemTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsLastQuickSlotEmptyHands() { }

	[CompilerGenerated]
	public IPrimitiveData<QuickSlotDescription> get_ItemUseRememberedQuickSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<InventorySlotDescription> get_ItemUseTargetInventorySlot() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastBlindedStateStartTickIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<QuickSlotDescription> get_LastQuickSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<MainMenuExitReasonDescription> get_MainMenuExitReason() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_MainMenuExitTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_MovementInertiaDisabledByCheat() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_NonLethalHitTs() { }

	[CompilerGenerated]
	public IPrimitiveData<ItemActionTypeDescription> get_ParamItemActionType() { }

	[CompilerGenerated]
	public IPrimitiveData<InventorySlotDescription> get_ParamSourceInventorySlot() { }

	[CompilerGenerated]
	public IPrimitiveData<PocketSlotDescription> get_ParamSourcePocketSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<EquipSlotDescription> get_ParamTargetEquipSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<InventorySlotDescription> get_ParamTargetInventorySlot() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ReloadIntention() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_Seed() { }

	[CompilerGenerated]
	public IPrimitiveData<QuickSlotDescription> get_SelectedQuickSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SprintCooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SprintTransitionEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_StaminaDecreaseDirection() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_StaminaDirectionChangeAmount() { }

	[CompilerGenerated]
	public TimestampData get_StaminaDirectionChangeTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SurrenderCooldownTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_TargetAiming() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_TeleportTs() { }

	[CompilerGenerated]
	public ReferenceMapData<ThrowableItemTypeDescription, IPrimitiveData`1<Int64>> get_ThrowableItemCooldown() { }

	[CompilerGenerated]
	public ReferenceMapData<TimeEffectTypeDescription, TimeEffectData> get_TimeEffects() { }

	[CompilerGenerated]
	public ReferenceMapData<UsableItemTypeDescription, IPrimitiveData`1<Int64>> get_UsableItemCooldown() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_VehicleLeaveTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_WeaponSpread() { }

}

