namespace Game.Realm.Map.InfoPanel;

public class RealmInfoSettlementOwnerView : RealmInfoModuleView
{
	internal enum SettlementOwnerState : int
	{
		HasNoOwner = 0,
		HasOwner = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <SettlementButton>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private TextLabel<String, String> _settlementOwner; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<SettlementOwnerState> <OwnerState>k__BackingField; //Field offset: 0x40

	public private EnumStateElement<SettlementOwnerState> OwnerState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView SettlementButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmInfoSettlementOwnerView() { }

	[CompilerGenerated]
	public EnumStateElement<SettlementOwnerState> get_OwnerState() { }

	[CompilerGenerated]
	public CompositeButtonView get_SettlementButton() { }

	[CompilerGenerated]
	private void set_OwnerState(EnumStateElement<SettlementOwnerState> value) { }

	[CompilerGenerated]
	private void set_SettlementButton(CompositeButtonView value) { }

	public void SetSettlementOwner(string tag, string name) { }

}

