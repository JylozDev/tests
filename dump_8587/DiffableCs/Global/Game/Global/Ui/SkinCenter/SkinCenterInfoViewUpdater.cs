namespace Game.Global.UI.SkinCenter;

public class SkinCenterInfoViewUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly SkinCenterInfoView _view; //Field offset: 0x18
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x20
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x28
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears; //Field offset: 0x30
	private readonly AchievementsModel _achievementsModel; //Field offset: 0x38
	private readonly DebtPaidByClientModel _debtPaidModel; //Field offset: 0x40
	private readonly SkinCenterShopPacksModel _shopPacksModel; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private readonly bool _isBattlePassAvailable; //Field offset: 0x58
	private readonly string _debtNotification; //Field offset: 0x60
	private readonly Text<Money> _buyText; //Field offset: 0x68
	private AchievementDescription _lastAchievementInInfoBox; //Field offset: 0x70
	private IEnumItem _lastBattlePassSkin; //Field offset: 0x78
	private BattlePassDescription _lastBattlePass; //Field offset: 0x80
	private bool _canGoToBattlePassReward; //Field offset: 0x88

	public SkinCenterInfoViewUpdater(SkinCenterDialogModel dialogModel, IImprisonmentYearsReadonlyModel imprisonmentYears, AchievementsModel achievementsModel, DebtPaidByClientModel debtPaidModel, SkinCenterShopPacksModel shopPacksModel, INow now, bool isBattlePassAvailable, SkinCenterInfoView view, GlobalScreenContent globalScreenContent) { }

	private bool CanGoToBattlePassReward(IEnumItem skin) { }

	private void Hide() { }

	private void SetBuyText(LocalizedString text) { }

	private void ShowByCarTab(CarSlotDescription carSlotDescription) { }

	private void ShowByCharacterTab(CharacterTabDescription characterTab) { }

	private void ShowByCharacterTabWithTattoo(CharacterTabDescription characterTab) { }

	private void ShowByEmotionTab(EmotionSlotDescription emotionSlotDescription) { }

	private void ShowByHelicopterTab(HelicopterSlotDescription helicopterSlotDescription) { }

	private void ShowByWeaponTab(WeaponBaseDescription weaponBaseDescription) { }

	public override void Update() { }

	private void UpdateAvailability(ITemporaryIdentified skin, int price, bool isDebtReward) { }

	private void UpdateName(LocalizedString name) { }

	private void UpdatePriceButtons(ITemporaryIdentified skin, int priceToBuy, bool isDebtReward) { }

	private void UpdateTattooButtons(bool isActive, int availableCount = 0, int count = 0) { }

}

