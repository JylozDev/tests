namespace Game.Battle.Taxes.Dialog.Elements;

public class ClanOwnerPanelView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClanEmblemView <Emblem>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[EnumInfo(typeof(OwnerState))]
	[SerializeField]
	private EnumStateElement<OwnerState> <OwnerStateElement>k__BackingField; //Field offset: 0x30

	public private ClanEmblemView Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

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

	public ClanOwnerPanelView() { }

	[CompilerGenerated]
	public ClanEmblemView get_Emblem() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_Name() { }

	[CompilerGenerated]
	private EnumStateElement<OwnerState> get_OwnerStateElement() { }

	[CompilerGenerated]
	private void set_Emblem(ClanEmblemView value) { }

	[CompilerGenerated]
	private void set_Name(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_OwnerStateElement(EnumStateElement<OwnerState> value) { }

	public void SetEmptyOwner() { }

	public void SetOwner(string ownerName, Sprite emblem, bool isPlayerOwner) { }

}

