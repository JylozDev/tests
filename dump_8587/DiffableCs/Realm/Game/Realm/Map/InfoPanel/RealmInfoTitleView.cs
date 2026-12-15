namespace Game.Realm.Map.InfoPanel;

public class RealmInfoTitleView : RealmInfoModuleView
{
	private enum SettlementNameType : int
	{
		Default = 0,
		Custom = 1,
	}

	private enum TitleType : int
	{
		Location = 0,
		Settlement = 1,
		Sector = 2,
		Building = 3,
	}

	[SerializeField]
	private LocalizeStringEvent _title; //Field offset: 0x30
	[SerializeField]
	private TextLabel<LocalizedString, String> _settlementDefaultName; //Field offset: 0x38
	[SerializeField]
	private TMP_Text _settlementCustomName; //Field offset: 0x40
	[SerializeField]
	private EnumStateElement<TitleType> _titleTypeState; //Field offset: 0x48
	[SerializeField]
	private EnumStateElement<SettlementNameType> _settlementNameType; //Field offset: 0x50
	[SerializeField]
	private Image _buildingImage; //Field offset: 0x58

	public RealmInfoTitleView() { }

	public void SetBuilding(LocalizedString name, Sprite icon) { }

	public void SetLocation(LocalizedString name) { }

	public void SetSector(LocalizedString name) { }

	public void SetSettlement(LocalizedString name, string number) { }

	public void SetSettlement(string settlementName) { }

}

