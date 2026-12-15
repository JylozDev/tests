namespace Models.Models.CharacterInterrupt;

public class CharacterInterruptModel
{
	private readonly int _id; //Field offset: 0x10
	private readonly FireModel _fireModel; //Field offset: 0x18
	private readonly SprintModel _sprintModel; //Field offset: 0x20
	private readonly WeaponReloadModel _weaponReloadModel; //Field offset: 0x28
	private readonly IPrimitiveModel<Boolean> _targetAiming; //Field offset: 0x30
	private readonly AimingModel _aimingModel; //Field offset: 0x38
	private readonly AimStateModel _aimStateModel; //Field offset: 0x40
	private readonly CrouchModel _crouchModel; //Field offset: 0x48
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x50
	private readonly CharacterMainMenuExitModel _mainMenuExitModel; //Field offset: 0x58
	private readonly ReloadParamsModel _reloadParamsModel; //Field offset: 0x60
	private readonly IntentionModel _reloadIntention; //Field offset: 0x68
	private readonly IntentionModel _crouchIntention; //Field offset: 0x70
	private readonly ContextMenuUseItemModel _contextMenuUseItemModel; //Field offset: 0x78
	private readonly InventoryUseItemModel _inventoryUseItemModel; //Field offset: 0x80
	private readonly RequestModel<InventoryUseItemInputInfo> _inventoryUseItemRequest; //Field offset: 0x88
	private readonly RequestModel<ItemActionTypeDescription> _itemActionRequest; //Field offset: 0x90
	private readonly IEventModel _weaponReloadEvent; //Field offset: 0x98
	private readonly SurrenderModel _surrenderModel; //Field offset: 0xA0
	private readonly BecomeRobberModel _becomeRobberModel; //Field offset: 0xA8
	private readonly VehicleLeaveModel _vehicleLeaveModel; //Field offset: 0xB0
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0xB8
	private readonly MeleeAttackModel _meleeAttackModel; //Field offset: 0xC0
	private readonly BattleStanceModel _battleStanceModel; //Field offset: 0xC8
	private readonly ArmedModel _armedModel; //Field offset: 0xD0
	private readonly BreakColliderModel _breakColliderModel; //Field offset: 0xD8
	private readonly KnockdownModel _knockdownModel; //Field offset: 0xE0
	private readonly RequestModel<EmotionDescription> _emotionRequest; //Field offset: 0xE8
	private readonly EmotionModel _emotionModel; //Field offset: 0xF0
	private readonly RequestModel<CrouchInputDescription> _crouchRequest; //Field offset: 0xF8
	private readonly IEventModel _shotInput; //Field offset: 0x100
	private readonly InteractModel _interactModel; //Field offset: 0x108
	private readonly RequestModel<QuickSlotDescription> _selectedQuickSlotRequest; //Field offset: 0x110
	private readonly ItemInHandsModel _itemInHandsModel; //Field offset: 0x118
	private readonly SelectedQuickSlotModel _selectedQuickSlotModel; //Field offset: 0x120
	private readonly LastQuickSlotModel _lastQuickSlotModel; //Field offset: 0x128
	private readonly CharacterImmuneStateModel _immuneStateModel; //Field offset: 0x130
	private readonly TakeInHandsIntentionOnEquipDelayEndsModel _takeInHandsIntentionOnEquipDelayEnds; //Field offset: 0x138
	private readonly BattleCharacterHoldingCellModel _holdingCellModel; //Field offset: 0x140
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x148

	public CharacterInterruptModel(int id, FireModel fireModel, SprintModel sprintModel, WeaponReloadModel weaponReloadModel, IPrimitiveModel<Boolean> targetAiming, AimingModel aimingModel, AimStateModel aimStateModel, CrouchModel crouchModel, ReloadParamsModel reloadParamsModel, IntentionModel reloadIntention, IntentionModel crouchIntention, ContextMenuUseItemModel contextMenuUseItemModel, InventoryUseItemModel inventoryUseItemModel, RequestModel<InventoryUseItemInputInfo> inventoryUseItemRequest, RequestModel<ItemActionTypeDescription> itemActionRequest, IEventModel weaponReloadEvent, SurrenderModel surrenderModel, BecomeRobberModel becomeRobberModel, VehicleLeaveModel vehicleLeaveModel, ArrestTargetModel arrestTargetModel, MeleeAttackModel meleeAttackModel, BattleStanceModel battleStanceModel, ArmedModel armedModel, BreakColliderModel breakColliderModel, KnockdownModel knockdownModel, RequestModel<EmotionDescription> emotionRequest, EmotionModel emotionModel, RequestModel<CrouchInputDescription> crouchRequest, IEventModel shotInput, InteractModel interactModel, RequestModel<QuickSlotDescription> selectedQuickSlotRequest, ItemInHandsModel itemInHandsModel, SelectedQuickSlotModel selectedQuickSlotModel, LastQuickSlotModel lastQuickSlotModel, ItemActionProcessModel itemActionProcessModel, CharacterMainMenuExitModel mainMenuExitModel, CharacterImmuneStateModel immuneStateModel, TakeInHandsIntentionOnEquipDelayEndsModel takeInHandsIntentionOnEquipDelayEnds, BattleCharacterHoldingCellModel holdingCellModel, ProlongedInteractionModel prolongedInteractionModel) { }

	private void ClearLastQuickSlot() { }

	public void ClearSprint() { }

	private void ClearSurrender() { }

	public void ClearThrowItem() { }

	private void ClearUseItem() { }

	public void Interrupt(long now, IWorldInterruptModel worldInterruptModel) { }

	public void InterruptAiming() { }

	public void InterruptAndClear(long now, IWorldInterruptModel worldInterruptModel) { }

	private void InterruptBecomeRobber() { }

	private void InterruptFire() { }

	private void InterruptFireCooldown() { }

	public void InterruptImmuneState(long now) { }

	private void InterruptTakeLootNode() { }

	private void InterruptTakeLootObject() { }

	public void InterruptUnlock() { }

	private void InterruptUseHideObject() { }

	public void InterruptVehicleLeave() { }

	public void InterruptWhen(CharacterInterruptionDependencyDescription interruptDescription, long now, IWorldInterruptModel worldInterruptModel) { }

	public void RememberAndUnselectItemInHands() { }

	public void RemoveImmuneState() { }

	public void StopArmedState() { }

	private void StopArrest(IWorldInterruptModel worldInterruptModel) { }

	private void StopArresting() { }

	public void StopArrestLoot() { }

	private void StopBattleStance() { }

	public void StopChargeCumulativeItem() { }

	public void StopCloseSafeInteraction(IWorldInterruptModel worldInterruptModel) { }

	public void StopCollectChargedCargoReward() { }

	public void StopCrouchHard() { }

	public void StopCrouchSoft() { }

	public void StopDefenseBlockInteraction() { }

	public void StopEmotion() { }

	public void StopEvict() { }

	private void StopForceArrestTarget() { }

	public void StopGetAccess() { }

	private void StopInteract() { }

	private void StopInterruptArresting(IWorldInterruptModel worldInterruptModel) { }

	private void StopKnockdownState() { }

	public void StopMainMenuExit() { }

	public void StopMeleeAttack() { }

	public void StopRefillEquip(IWorldInterruptModel worldInterruptModel) { }

	public void StopReload(long now) { }

	public void StopRemoveDrill() { }

	public void StopRemovePoopPile() { }

	public void StopRepairBreach() { }

	public void StopRepairLaunderingCable() { }

	public void StopResetAccess() { }

	private void StopRevivalCharacter(long now, IWorldInterruptModel worldInterruptModel) { }

	public void StopSecurityAlarmCommand() { }

	public void StopSetDrill() { }

	private void StopSprint() { }

	public void StopSurrender(long now) { }

	public void StopTakeCargo() { }

	public void StopTakeCash() { }

	public void StopThrowItem() { }

	public void StopUseFirstAidCabinet() { }

	public void StopUseItem() { }

	public void StopUsePointOfInterest() { }

	public void UnselectItemInHands() { }

	private void UnsetTakeInHandsIntentionOnEquipDelay() { }

}

