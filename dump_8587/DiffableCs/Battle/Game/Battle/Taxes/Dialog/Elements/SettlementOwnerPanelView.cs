namespace Game.Battle.Taxes.Dialog.Elements;

public class SettlementOwnerPanelView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[EnumInfo(typeof(OwnerState))]
	[SerializeField]
	private EnumStateElement<OwnerState> <OwnerStateElement>k__BackingField; //Field offset: 0x28

	public private TextMeshProUGUI Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private EnumStateElement<OwnerState> OwnerStateElement
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SettlementOwnerPanelView() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_Name() { }

	[CompilerGenerated]
	private EnumStateElement<OwnerState> get_OwnerStateElement() { }

	[CompilerGenerated]
	private void set_Name(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_OwnerStateElement(EnumStateElement<OwnerState> value) { }

	public void SetEmptyOwner() { }

	public void SetOwner(string ownerName, bool isPlayerOwner) { }

}

