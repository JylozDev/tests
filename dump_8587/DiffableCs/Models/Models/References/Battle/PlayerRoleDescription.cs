namespace Models.References.Battle;

[BinarySerializable]
public class PlayerRoleDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <DropLootOnDeath>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <BreakItemsOnDeath>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private readonly bool <DiesOnLeave>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private readonly bool <DiesOnBattleStopByPlayersCount>k__BackingField; //Field offset: 0x23
	[CompilerGenerated]
	private readonly bool <CanTakeItemInHands>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <CanDealDamage>k__BackingField; //Field offset: 0x25
	[CompilerGenerated]
	private readonly bool <CanLootEntities>k__BackingField; //Field offset: 0x26
	[CompilerGenerated]
	private readonly bool <CanTakeCharacterLoot>k__BackingField; //Field offset: 0x27
	[CompilerGenerated]
	private readonly bool <CanTakeVehicleLoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <CanUseTrader>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private readonly bool <CanBreakColliders>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private readonly bool <CanUnlock>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private readonly bool <OwnedVehicleTrunkBreachAvailable>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly bool <UseSpecialVehicle>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private readonly VehicleGroupType <SpecialVehicleGroupType>k__BackingField; //Field offset: 0x2E
	[CompilerGenerated]
	private readonly bool <CanArrestLoot>k__BackingField; //Field offset: 0x2F
	[CompilerGenerated]
	private readonly float <RestoreHealthMax>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <RestoreHealthDelay>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly long <RestoreHealthPeriod>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly int <RestoreHealthAmount>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <CanChangeInventory>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly bool <CanUseItemsInInventory>k__BackingField; //Field offset: 0x4D
	[CompilerGenerated]
	private readonly bool <CanVisibleSecurityAlarmMarkers>k__BackingField; //Field offset: 0x4E
	[CompilerGenerated]
	private readonly bool <TakesDamageThroughArmor>k__BackingField; //Field offset: 0x4F
	[CompilerGenerated]
	private readonly bool <CanUseHeal>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly bool <CanUseEquippedItemsFromInventory>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private readonly bool <CanRespawn>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	private readonly bool <NeedAutoRespawn>k__BackingField; //Field offset: 0x53
	[CompilerGenerated]
	private readonly bool <NicknameSameRoleVisibleThroughWall>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly bool <UseLootBagSkin>k__BackingField; //Field offset: 0x55
	[CompilerGenerated]
	private readonly bool <CanHackSecurityPanel>k__BackingField; //Field offset: 0x56
	[CompilerGenerated]
	private readonly bool <CanRepairSecurityPanel>k__BackingField; //Field offset: 0x57
	[CompilerGenerated]
	private readonly bool <CanScannedMetalDetector>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly bool <IsSurrenderCommandAvailable>k__BackingField; //Field offset: 0x59
	[CompilerGenerated]
	private readonly bool <CanSeeCopVehicleAlways>k__BackingField; //Field offset: 0x5A
	[CompilerGenerated]
	private readonly bool <CanSeeCopCarsWithPoliceRadio>k__BackingField; //Field offset: 0x5B
	[CompilerGenerated]
	private readonly bool <CanSeeKillLogsWithPoliceRadio>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly bool <AlwaysSeeKillLogs>k__BackingField; //Field offset: 0x5D
	[CompilerGenerated]
	private readonly bool <CanTakeCargo>k__BackingField; //Field offset: 0x5E
	[CompilerGenerated]
	private readonly bool <CanExchangeCargo>k__BackingField; //Field offset: 0x5F
	[CompilerGenerated]
	private readonly bool <CanRemoveDrill>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly bool <IsMaskByCustomizationVisible>k__BackingField; //Field offset: 0x61
	[CompilerGenerated]
	private readonly bool <RemoveVehicleOnDisconnect>k__BackingField; //Field offset: 0x62
	[CompilerGenerated]
	private readonly bool <SpawnVehicleLootOnSuicide>k__BackingField; //Field offset: 0x63
	[CompilerGenerated]
	private readonly long <MainMenuExitDelay>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IReadOnlyList<Int64> <RespawnCooldowns>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly long <DeathStreakTimerDuration>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly int <KillCumulativePoints>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly bool <CanChargeCumulativeItem>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private readonly bool <CanOpenBankAccount>k__BackingField; //Field offset: 0x85
	[CompilerGenerated]
	private readonly IReadOnlyList<UserTargetBattleDescription> <TargetBattlesAfterDeathOrArrest>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IReadOnlyList<UserTargetBattleDescription> <TargetBattlesAfterDisconnect>k__BackingField; //Field offset: 0x90

	public bool AlwaysSeeKillLogs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool BreakItemsOnDeath
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanAcceptBribe
	{
		 get { } //Length: 7
	}

	public bool CanAim
	{
		 get { } //Length: 5
	}

	public bool CanArrest
	{
		 get { } //Length: 7
	}

	public bool CanArrestLoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanBeArrested
	{
		 get { } //Length: 7
	}

	public bool CanBecomeCitizen
	{
		 get { } //Length: 7
	}

	public bool CanBecomeCop
	{
		 get { } //Length: 7
	}

	public bool CanBecomeRobber
	{
		 get { } //Length: 7
	}

	public bool CanBeKnockedOut
	{
		 get { } //Length: 18
	}

	public bool CanBreakColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanChangeCopPreset
	{
		 get { } //Length: 7
	}

	public bool CanChangeInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanChargeCumulativeItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool CanClaimInventoryItems
	{
		 get { } //Length: 5
	}

	public bool CanDealDamage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanEquipCopPreset
	{
		 get { } //Length: 7
	}

	public bool CanExchangeCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanExchangeCurrency
	{
		 get { } //Length: 7
	}

	public bool CanForceArrest
	{
		 get { } //Length: 7
	}

	public bool CanGetAccess
	{
		 get { } //Length: 7
	}

	public bool CanHackSecurityPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanHitCamera
	{
		 get { } //Length: 7
	}

	public bool CanHitNpc
	{
		 get { } //Length: 7
	}

	public bool CanHitSurrendered
	{
		 get { } //Length: 7
	}

	public bool CanInteractWithBuyer
	{
		 get { } //Length: 43
	}

	public bool CanInterruptArresting
	{
		 get { } //Length: 7
	}

	public bool CanJoinClanBattle
	{
		 get { } //Length: 46
	}

	public bool CanLootEntities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanLoseEverythingWhenResettingLayer
	{
		 get { } //Length: 48
	}

	public bool CanMeleeAttack
	{
		 get { } //Length: 5
	}

	public bool CanOfferBribe
	{
		 get { } //Length: 7
	}

	public bool CanOpenBankAccount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool CanRefillCopAmmo
	{
		 get { } //Length: 7
	}

	public bool CanReloadInHands
	{
		 get { } //Length: 5
	}

	public bool CanReloadInInventory
	{
		 get { } //Length: 5
	}

	public bool CanRemoveDrill
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanRentCar
	{
		 get { } //Length: 8
	}

	public bool CanRepairSecurityPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanResetAccess
	{
		 get { } //Length: 7
	}

	public bool CanRespawn
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanScannedMetalDetector
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanSeeCopCarsWithPoliceRadio
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanSeeCopVehicleAlways
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanSeeKillLogsWithPoliceRadio
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanShoot
	{
		 get { } //Length: 14
	}

	public bool CanShowArmor
	{
		 get { } //Length: 46
	}

	public bool CanSurrender
	{
		 get { } //Length: 7
	}

	public bool CanTakeBattlePassPointsForKill
	{
		 get { } //Length: 43
	}

	public bool CanTakeCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanTakeCharacterLoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanTakeItemInHands
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanTakeVehicleLoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanThrow
	{
		 get { } //Length: 14
	}

	public bool CanTriggerSoundUponLeavingACashZone
	{
		 get { } //Length: 57
	}

	public bool CanUnlock
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanUnlockVendorTreeNodes
	{
		 get { } //Length: 5
	}

	public bool CanUseBollard
	{
		 get { } //Length: 7
	}

	public bool CanUseConsumableItem
	{
		 get { } //Length: 5
	}

	public bool CanUseCopRewardBox
	{
		 get { } //Length: 7
	}

	public bool CanUseEquippedItemsFromInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanUseHeal
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanUseItemsInHands
	{
		 get { } //Length: 5
	}

	public bool CanUseItemsInInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanUseMap
	{
		 get { } //Length: 18
	}

	public bool CanUsePersonalRepository
	{
		 get { } //Length: 5
	}

	public bool CanUsePoliceBadgeRepository
	{
		 get { } //Length: 7
	}

	public bool CanUseSirenBuff
	{
		 get { } //Length: 7
	}

	public bool CanUseTrader
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanVisibleSecurityAlarmMarkers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanWithdrawCash
	{
		 get { } //Length: 18
	}

	public long DeathStreakTimerDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool DiesOnBattleStopByPlayersCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool DiesOnLeave
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool DropLootOnDeath
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasAuthority
	{
		 get { } //Length: 7
	}

	public bool HasClanBattleTeam
	{
		 get { } //Length: 7
	}

	public bool HasCopPaid
	{
		 get { } //Length: 7
	}

	public bool HasCopSalary
	{
		 get { } //Length: 7
	}

	public bool HasDetentionPoints
	{
		 get { } //Length: 43
	}

	public bool HasWantedPoints
	{
		 get { } //Length: 7
	}

	public bool IsBagVisible
	{
		 get { } //Length: 71
	}

	public bool IsBlockingBuildingReset
	{
		 get { } //Length: 43
	}

	[Obsolete("Create/Use flags")]
	public bool IsCitizen
	{
		 get { } //Length: 118
	}

	[Obsolete("Create/Use flags")]
	public bool IsCivilian
	{
		 get { } //Length: 43
	}

	[Obsolete("Create/Use flags")]
	public bool IsClanBattleMember
	{
		 get { } //Length: 118
	}

	[Obsolete("Create/Use flags")]
	public bool IsCop
	{
		 get { } //Length: 118
	}

	[Obsolete("Create/Use flags")]
	public bool IsHubber
	{
		 get { } //Length: 118
	}

	public bool IsMaskByCustomizationVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsMaskVisible
	{
		 get { } //Length: 43
	}

	public bool IsOutsideLaw
	{
		 get { } //Length: 43
	}

	[Obsolete("Create/Use flags")]
	public bool IsPrisoner
	{
		 get { } //Length: 118
	}

	[Obsolete("Create/Use flags")]
	public bool IsRobber
	{
		 get { } //Length: 118
	}

	[Obsolete("Create/Use flags")]
	public bool IsSettler
	{
		 get { } //Length: 118
	}

	public bool IsSurrenderCommandAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int KillCumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public long MainMenuExitDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool NeedAutoRespawn
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool NeedHideCurrency
	{
		 get { } //Length: 7
	}

	public bool NicknameSameRoleVisibleThroughWall
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool OwnedVehicleTrunkBreachAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool RemoveVehicleOnDisconnect
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int64> RespawnCooldowns
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RestoreHealthAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long RestoreHealthDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float RestoreHealthMax
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long RestoreHealthPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool SpawnVehicleLootOnSuicide
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool SpawnVehicleLootOnTeleport
	{
		 get { } //Length: 46
	}

	public VehicleGroupType SpecialVehicleGroupType
	{
		[CompilerGenerated]
		 get { } //Length: 1241
	}

	public bool TakesDamageThroughArmor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<UserTargetBattleDescription> TargetBattlesAfterDeathOrArrest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<UserTargetBattleDescription> TargetBattlesAfterDisconnect
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool UseCopRespawnPoints
	{
		 get { } //Length: 7
	}

	public bool UseLootBagSkin
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool UseSpecialVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRoleDescription(string id, int index, bool dropLootOnDeath, bool breakItemsOnDeath, bool diesOnLeave, bool diesOnBattleStopByPlayersCount, bool canTakeItemInHands, bool canDealDamage, bool canLootEntities, bool canUseTrader, bool canUnlock, bool ownedVehicleTrunkBreachAvailable, bool canArrestLoot, bool canRemoveDrill, float restoreHealthMax, long restoreHealthDelay, long restoreHealthPeriod, int restoreHealthAmount, bool canChangeInventory, bool canUseItemsInInventory, bool canVisibleSecurityAlarmMarkers, bool isMaskByCustomizationVisible, bool takesDamageThroughArmor, bool canUseHeal, bool canUseEquippedItemsFromInventory, bool nicknameSameRoleVisibleThroughWall, bool useLootBagSkin, bool canHackSecurityPanel, bool canRepairSecurityPanel, bool canScannedMetalDetector, bool isSurrenderCommandAvailable, bool canRespawn, bool needAutoRespawn, bool canSeeCopCarsWithPoliceRadio, bool canSeeKillLogsWithPoliceRadio, bool alwaysSeeKillLogs, bool canBreakColliders, bool canTakeCargo, bool useSpecialVehicle, VehicleGroupType specialVehicleGroupType, bool canExchangeCargo, bool canTakeCharacterLoot, bool canTakeVehicleLoot, bool removeVehicleOnDisconnect, bool spawnVehicleLootOnSuicide, long mainMenuExitDelay, IReadOnlyList<Int64> respawnCooldowns, long deathStreakTimerDuration, int killCumulativePoints, bool canChargeCumulativeItem, bool canOpenBankAccount, bool canSeeCopVehicleAlways, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDeathOrArrest, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDisconnect) { }

	[CompilerGenerated]
	public bool get_AlwaysSeeKillLogs() { }

	[CompilerGenerated]
	public bool get_BreakItemsOnDeath() { }

	public bool get_CanAcceptBribe() { }

	public bool get_CanAim() { }

	public bool get_CanArrest() { }

	[CompilerGenerated]
	public bool get_CanArrestLoot() { }

	public bool get_CanBeArrested() { }

	public bool get_CanBecomeCitizen() { }

	public bool get_CanBecomeCop() { }

	public bool get_CanBecomeRobber() { }

	public bool get_CanBeKnockedOut() { }

	[CompilerGenerated]
	public bool get_CanBreakColliders() { }

	public bool get_CanChangeCopPreset() { }

	[CompilerGenerated]
	public bool get_CanChangeInventory() { }

	[CompilerGenerated]
	public bool get_CanChargeCumulativeItem() { }

	public bool get_CanClaimInventoryItems() { }

	[CompilerGenerated]
	public bool get_CanDealDamage() { }

	public bool get_CanEquipCopPreset() { }

	[CompilerGenerated]
	public bool get_CanExchangeCargo() { }

	public bool get_CanExchangeCurrency() { }

	public bool get_CanForceArrest() { }

	public bool get_CanGetAccess() { }

	[CompilerGenerated]
	public bool get_CanHackSecurityPanel() { }

	public bool get_CanHitCamera() { }

	public bool get_CanHitNpc() { }

	public bool get_CanHitSurrendered() { }

	public bool get_CanInteractWithBuyer() { }

	public bool get_CanInterruptArresting() { }

	public bool get_CanJoinClanBattle() { }

	[CompilerGenerated]
	public bool get_CanLootEntities() { }

	public bool get_CanLoseEverythingWhenResettingLayer() { }

	public bool get_CanMeleeAttack() { }

	public bool get_CanOfferBribe() { }

	[CompilerGenerated]
	public bool get_CanOpenBankAccount() { }

	public bool get_CanRefillCopAmmo() { }

	public bool get_CanReloadInHands() { }

	public bool get_CanReloadInInventory() { }

	[CompilerGenerated]
	public bool get_CanRemoveDrill() { }

	public bool get_CanRentCar() { }

	[CompilerGenerated]
	public bool get_CanRepairSecurityPanel() { }

	public bool get_CanResetAccess() { }

	[CompilerGenerated]
	public bool get_CanRespawn() { }

	[CompilerGenerated]
	public bool get_CanScannedMetalDetector() { }

	[CompilerGenerated]
	public bool get_CanSeeCopCarsWithPoliceRadio() { }

	[CompilerGenerated]
	public bool get_CanSeeCopVehicleAlways() { }

	[CompilerGenerated]
	public bool get_CanSeeKillLogsWithPoliceRadio() { }

	public bool get_CanShoot() { }

	public bool get_CanShowArmor() { }

	public bool get_CanSurrender() { }

	public bool get_CanTakeBattlePassPointsForKill() { }

	[CompilerGenerated]
	public bool get_CanTakeCargo() { }

	[CompilerGenerated]
	public bool get_CanTakeCharacterLoot() { }

	[CompilerGenerated]
	public bool get_CanTakeItemInHands() { }

	[CompilerGenerated]
	public bool get_CanTakeVehicleLoot() { }

	public bool get_CanThrow() { }

	public bool get_CanTriggerSoundUponLeavingACashZone() { }

	[CompilerGenerated]
	public bool get_CanUnlock() { }

	public bool get_CanUnlockVendorTreeNodes() { }

	public bool get_CanUseBollard() { }

	public bool get_CanUseConsumableItem() { }

	public bool get_CanUseCopRewardBox() { }

	[CompilerGenerated]
	public bool get_CanUseEquippedItemsFromInventory() { }

	[CompilerGenerated]
	public bool get_CanUseHeal() { }

	public bool get_CanUseItemsInHands() { }

	[CompilerGenerated]
	public bool get_CanUseItemsInInventory() { }

	public bool get_CanUseMap() { }

	public bool get_CanUsePersonalRepository() { }

	public bool get_CanUsePoliceBadgeRepository() { }

	public bool get_CanUseSirenBuff() { }

	[CompilerGenerated]
	public bool get_CanUseTrader() { }

	[CompilerGenerated]
	public bool get_CanVisibleSecurityAlarmMarkers() { }

	public bool get_CanWithdrawCash() { }

	[CompilerGenerated]
	public long get_DeathStreakTimerDuration() { }

	[CompilerGenerated]
	public bool get_DiesOnBattleStopByPlayersCount() { }

	[CompilerGenerated]
	public bool get_DiesOnLeave() { }

	[CompilerGenerated]
	public bool get_DropLootOnDeath() { }

	public bool get_HasAuthority() { }

	public bool get_HasClanBattleTeam() { }

	public bool get_HasCopPaid() { }

	public bool get_HasCopSalary() { }

	public bool get_HasDetentionPoints() { }

	public bool get_HasWantedPoints() { }

	public bool get_IsBagVisible() { }

	public bool get_IsBlockingBuildingReset() { }

	public bool get_IsCitizen() { }

	public bool get_IsCivilian() { }

	public bool get_IsClanBattleMember() { }

	public bool get_IsCop() { }

	public bool get_IsHubber() { }

	[CompilerGenerated]
	public bool get_IsMaskByCustomizationVisible() { }

	public bool get_IsMaskVisible() { }

	public bool get_IsOutsideLaw() { }

	public bool get_IsPrisoner() { }

	public bool get_IsRobber() { }

	public bool get_IsSettler() { }

	[CompilerGenerated]
	public bool get_IsSurrenderCommandAvailable() { }

	[CompilerGenerated]
	public int get_KillCumulativePoints() { }

	[CompilerGenerated]
	public long get_MainMenuExitDelay() { }

	[CompilerGenerated]
	public bool get_NeedAutoRespawn() { }

	public bool get_NeedHideCurrency() { }

	[CompilerGenerated]
	public bool get_NicknameSameRoleVisibleThroughWall() { }

	[CompilerGenerated]
	public bool get_OwnedVehicleTrunkBreachAvailable() { }

	[CompilerGenerated]
	public bool get_RemoveVehicleOnDisconnect() { }

	[CompilerGenerated]
	public IReadOnlyList<Int64> get_RespawnCooldowns() { }

	[CompilerGenerated]
	public int get_RestoreHealthAmount() { }

	[CompilerGenerated]
	public long get_RestoreHealthDelay() { }

	[CompilerGenerated]
	public float get_RestoreHealthMax() { }

	[CompilerGenerated]
	public long get_RestoreHealthPeriod() { }

	[CompilerGenerated]
	public bool get_SpawnVehicleLootOnSuicide() { }

	public bool get_SpawnVehicleLootOnTeleport() { }

	[CompilerGenerated]
	public VehicleGroupType get_SpecialVehicleGroupType() { }

	[CompilerGenerated]
	public bool get_TakesDamageThroughArmor() { }

	[CompilerGenerated]
	public IReadOnlyList<UserTargetBattleDescription> get_TargetBattlesAfterDeathOrArrest() { }

	[CompilerGenerated]
	public IReadOnlyList<UserTargetBattleDescription> get_TargetBattlesAfterDisconnect() { }

	public bool get_UseCopRespawnPoints() { }

	[CompilerGenerated]
	public bool get_UseLootBagSkin() { }

	[CompilerGenerated]
	public bool get_UseSpecialVehicle() { }

}

