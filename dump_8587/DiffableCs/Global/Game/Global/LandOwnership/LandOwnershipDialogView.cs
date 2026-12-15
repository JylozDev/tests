namespace Game.Global.LandOwnership;

public class LandOwnershipDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CloseButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<TabView`1<LandOwnershipTabs>> <Tabs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LandOwnershipSettlementView <LandOwnershipSettlementView>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private StateGroup _containersState; //Field offset: 0x38

	public private CompositeButtonView CloseButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LandOwnershipSettlementView LandOwnershipSettlementView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<TabView`1<LandOwnershipTabs>> Tabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LandOwnershipDialogView() { }

	[CompilerGenerated]
	public CompositeButtonView get_CloseButton() { }

	[CompilerGenerated]
	public LandOwnershipSettlementView get_LandOwnershipSettlementView() { }

	[CompilerGenerated]
	public List<TabView`1<LandOwnershipTabs>> get_Tabs() { }

	[CompilerGenerated]
	private void set_CloseButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_LandOwnershipSettlementView(LandOwnershipSettlementView value) { }

	[CompilerGenerated]
	private void set_Tabs(List<TabView`1<LandOwnershipTabs>> value) { }

	public void SetTabActive(LandOwnershipTabs tab) { }

}

