namespace Game.Global.LandOwnership.Settlement;

public class SettlementCardView : MonoBehaviour
{
	private enum StateType : int
	{
		Waiting = 0,
		Ready = 1,
	}

	[SerializeField]
	private TextLabel<LocalizedString, String, Int32> _settlementDefaultName; //Field offset: 0x20
	[SerializeField]
	private TextLabel<String> _settlementName; //Field offset: 0x28
	[SerializeField]
	private GameObject _active; //Field offset: 0x30
	[SerializeField]
	private GameObject _empty; //Field offset: 0x38
	[SerializeField]
	private Image _image; //Field offset: 0x40
	[SerializeField]
	private EnumStateElement<BuildingBonus> _buildingState; //Field offset: 0x48
	[SerializeField]
	private EnumStateElement<StateType> _taxPointState; //Field offset: 0x50
	[SerializeField]
	private DateView _taxPointTime; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private SpecialBuildingInfo <Info>k__BackingField; //Field offset: 0x60

	public private SpecialBuildingInfo Info
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SettlementCardView() { }

	[CompilerGenerated]
	public SpecialBuildingInfo get_Info() { }

	public void HideBuildingBonus() { }

	[CompilerGenerated]
	private void set_Info(SpecialBuildingInfo value) { }

	public void SetCard(string settlementName, LocalizedString sectorName, string tierSymbol, int settlementNumber, Sprite settlementSprite) { }

	public void SetEmpty() { }

	public void SetHiddenCard(string hiddenInfo, Sprite settlementSprite) { }

	public void SetReadyTaxPoint(bool isActive) { }

	public void SetTaxPointTime(long time) { }

	public void ShowBuildingBonus(SettlementBuildingViewDescription settlementBuildingViewDescription, SettlementBuildingBonusDescription bonus) { }

}

