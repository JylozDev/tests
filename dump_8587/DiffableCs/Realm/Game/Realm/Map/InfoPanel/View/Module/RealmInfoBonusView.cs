namespace Game.Realm.Map.InfoPanel.View.Module;

public class RealmInfoBonusView : RealmInfoModuleView
{
	[SerializeField]
	private LocalizeStringEvent _settlerBonusLocalize; //Field offset: 0x30
	private Variable<Single> _traderDiscount; //Field offset: 0x38
	private Variable<Single> _bonusRewardProbability; //Field offset: 0x40
	private Variable<Int32> _sellingBonus; //Field offset: 0x48
	private bool _localizationIsInitialized; //Field offset: 0x50

	public RealmInfoBonusView() { }

	private void InitLocalizationKeys() { }

	public void SetBuilding(SettlementBuildingViewDescription buildingViewDescription, SettlementBuildingBonusDescription bonus) { }

	public void SetLocalize(LocalizedString localizedString) { }

	public void SetSellingBonus(LocalizedString localizedString, int bonus) { }

}

