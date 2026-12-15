namespace Game.Global.BattlePass;

public class BattlePassInputUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly SkinCenterBattlePassModel _skinCenterBattlePassModel; //Field offset: 0x20
	private readonly SkinCenterBattlePassViewModel _skinCenterBattlePassViewModel; //Field offset: 0x28
	private readonly BattlePassPremiumDialogModel _premiumDialogModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly BattlePassPurchaseRules _purchaseRules; //Field offset: 0x40
	private readonly TriggerMode _tooltipTriggerMode; //Field offset: 0x48
	private readonly SwipeView _swipeView; //Field offset: 0x50
	private readonly PointerButtonView _bannerMainRewardTooltipButton; //Field offset: 0x58
	private readonly PointerButtonView _cosmeticTooltipButton; //Field offset: 0x60
	private readonly IUpdater[] _updaters; //Field offset: 0x68

	public BattlePassInputUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassPremiumDialogModel premiumDialogModel, GlobalUISoundModel uiSoundModel, BattlePassPurchaseRules purchaseRules, TriggerMode tooltipTriggerMode, InputAction useAction, InputAction clickAction, SkinCenterDialogView view) { }

	private bool IsRewardsScrolling() { }

	private void OnArrowLeft() { }

	private void OnArrowRight() { }

	private void OnBannerRewardClicked(BattlePassRewardId reward) { }

	private void OnBuyPremium() { }

	private void OnBuyReward() { }

	private void OnOpenRewards() { }

	private void OnPageIndicatorClicked(int pageIndex) { }

	private void OnPagesScrolled(int direction) { }

	private void OnRewardClicked(BattlePassRewardId reward) { }

	private void OnSexSwitch() { }

	private void OnShowRewardSkin() { }

	private void SwitchWeapon(int offset) { }

	public override void Update() { }

	private void UpdateSwipe() { }

	private void UpdateTooltipInput(bool isActive, PointerButtonView button, InputModel input) { }

}

