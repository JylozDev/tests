namespace Game.Global.UI;

public class SpecialBuildingInfo
{
	[SerializeField]
	private LocalizeStringEvent _buildingName; //Field offset: 0x10
	[SerializeField]
	private LocalizeStringEvent _ownerBonusLocalize; //Field offset: 0x18
	[SerializeField]
	private LocalizeStringEvent _settlerBonusLocalize; //Field offset: 0x20
	[SerializeField]
	private Image _buildingIcon; //Field offset: 0x28
	private Variable<Single> _ownerLaunderingDirtyCashPerPeriodModifier; //Field offset: 0x30
	private Variable<Single> _traderDiscount; //Field offset: 0x38
	private Variable<Single> _bonusRewardProbability; //Field offset: 0x40
	private bool _localizationIsInitialized; //Field offset: 0x48

	public SpecialBuildingInfo() { }

	private void InitLocalizationKeys() { }

	public void SetBuilding(SettlementBuildingViewDescription buildingViewDescription, SettlementBuildingBonusDescription bonus) { }

}

