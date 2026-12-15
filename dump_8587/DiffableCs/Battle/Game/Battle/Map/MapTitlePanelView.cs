namespace Game.Battle.Map;

public class MapTitlePanelView
{
	private enum LocationType : int
	{
		City = 0,
		Settlement = 1,
	}

	private enum OwnerType : int
	{
		CanBeOwner = 0,
		NoOwner = 1,
	}

	[SerializeField]
	private TextLabel<LocalizedString, String> _locationSettlementDefaultName; //Field offset: 0x10
	[SerializeField]
	private TMP_Text _locationSettlementName; //Field offset: 0x18
	[SerializeField]
	private TextLabel<String, String> _ownerLabel; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _locationCityName; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _locationCitySubtitle; //Field offset: 0x30
	[SerializeField]
	private GameObject _locationCitySubtitleObject; //Field offset: 0x38
	[SerializeField]
	private EnumStateElement<LocationType> _locationTypeStateGroup; //Field offset: 0x40
	[SerializeField]
	private EnumStateElement<OwnerType> _canBuySettlementState; //Field offset: 0x48

	public MapTitlePanelView() { }

	public void SetBattleName(LocalizedString title, LocalizedString subtitle) { }

	public void SetSettlement(string ownerTag, string settlementName, LocalizedString title, string suffix, string locationOwner, bool canBuySettlement) { }

}

