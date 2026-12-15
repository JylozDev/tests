namespace Game.Battle.Use;

public class UseViewUpdater : IUpdater
{
	private readonly PreferredTargetModel _preferredTargetModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly LocationDescription _locationDescription; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly GlobalModel _globalModel; //Field offset: 0x30
	private readonly UseView _useView; //Field offset: 0x38
	private readonly CarSkinViewDescriptions _carSkinViewDescriptions; //Field offset: 0x40
	private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions; //Field offset: 0x48
	private readonly HintTipKeys _hintTipKeys; //Field offset: 0x50
	private readonly HideObjectViewDescriptions _hideObjectViewDescriptions; //Field offset: 0x58
	private readonly INow _now; //Field offset: 0x60

	public UseViewUpdater(BattleModel battleModel, GlobalModel globalModel, UseView useView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void DisableTargetItemView() { }

	private LocalizedString GetVehicleNameByEntityModel(IEntityModel entityModel) { }

	private bool HasIntentionToLeaveVehicle(PlayerEntityModel player) { }

	public override void Update() { }

	private void UpdateHideObjectView(PlayerEntityModel player) { }

	private void UpdateInvalidNotification(ITargetProvider target) { }

	private static void UpdateMultiTargetItem(bool objectValid, UseHintView view, ITargetActionItem item) { }

	private void UpdateTargetItem(ITargetObject targetObject, ITargetProvider target) { }

	private void UpdateTargetItemViewName(TargetName target) { }

	private void UpdateTargetItemViewRare(TargetName target) { }

	private void UpdateVehicleLeaveView(PlayerEntityModel player) { }

}

