namespace Game.Global.UI.SideMenu.Dialog.Updaters;

public class SideMenuViewUpdater : IUpdater
{
	private readonly SideMenuDialogScreenModel _dialogModel; //Field offset: 0x10
	private readonly ButtonsView _buttonsView; //Field offset: 0x18
	private readonly UnlockedSkinsPrefsModel _unlockedSkinsPrefsModel; //Field offset: 0x20
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x28
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x30
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x38
	private readonly BattlePassPointsModel _battlePassPoints; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private bool _isCodexIndicatorActive; //Field offset: 0x50
	private bool _isReputationIndicatorActive; //Field offset: 0x51
	private bool _isMailIndicatorActive; //Field offset: 0x52
	private bool _isVendorTreeIndicatorActive; //Field offset: 0x53
	private int _unlockedSkins; //Field offset: 0x54
	private bool _hasBattlePassReward; //Field offset: 0x58
	private BattlePassDescription _battlePass; //Field offset: 0x60
	private int _claimedRewardsCount; //Field offset: 0x68
	private bool _isPremiumBought; //Field offset: 0x6C
	private bool _isMainRewardClaimed; //Field offset: 0x6D
	private int _battlePassPointsValue; //Field offset: 0x70

	public SideMenuViewUpdater(SideMenuDialogScreenModel dialogModel, ButtonsView buttonsView, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel, PlayerPrefsModel playerPrefsModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassPointsModel battlePassPoints, INow now) { }

	private bool HasBattlePassReward() { }

	private void ResolveCodexIndicator() { }

	private void ResolveReputatuionIndicator() { }

	private void ResolveSkinCenterIndicator(bool force) { }

	private void ResolveVendorTreeIndicator(bool force = false) { }

	public override void Update() { }

}

