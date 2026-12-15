namespace Game.Battle.Laptop;

public class LaptopDialogView : MonoBehaviour
{
	internal enum BonusType : int
	{
		None = -1,
		Weapon = 0,
		Equipment = 1,
	}

	internal enum DialogType : int
	{
		Laptop = 0,
		Lenny = 1,
		Npc = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private TraderShowcaseView <TraderShowcaseView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SellDropAreaView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ChosenCompositeButtonView[] <Tabs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ChosenCompositeButtonView[] <SubTabs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <BonusText>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private StateImage <BonusIconState>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private MoneyView <DirtyCashView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<DialogType> <DialogState>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private InventoryUiView <InventoryUIView>k__BackingField; //Field offset: 0x60
	[SerializeField]
	private LocalizeStringEvent _title; //Field offset: 0x68
	[SerializeField]
	private LocalizeStringEvent[] _backgroundTitles; //Field offset: 0x70

	public private StateImage BonusIconState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> BonusText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<DialogType> DialogState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MoneyView DirtyCashView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryUiView InventoryUIView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SellDropAreaView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ChosenCompositeButtonView[] SubTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ChosenCompositeButtonView[] Tabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TraderShowcaseView TraderShowcaseView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LaptopDialogView() { }

	[CompilerGenerated]
	public StateImage get_BonusIconState() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_BonusText() { }

	[CompilerGenerated]
	public EnumStateElement<DialogType> get_DialogState() { }

	[CompilerGenerated]
	public MoneyView get_DirtyCashView() { }

	[CompilerGenerated]
	public InventoryUiView get_InventoryUIView() { }

	[CompilerGenerated]
	public GameObject get_SellDropAreaView() { }

	[CompilerGenerated]
	public ChosenCompositeButtonView[] get_SubTabs() { }

	[CompilerGenerated]
	public ChosenCompositeButtonView[] get_Tabs() { }

	[CompilerGenerated]
	public TraderShowcaseView get_TraderShowcaseView() { }

	[CompilerGenerated]
	private void set_BonusIconState(StateImage value) { }

	[CompilerGenerated]
	private void set_BonusText(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_DialogState(EnumStateElement<DialogType> value) { }

	[CompilerGenerated]
	private void set_DirtyCashView(MoneyView value) { }

	[CompilerGenerated]
	private void set_InventoryUIView(InventoryUiView value) { }

	[CompilerGenerated]
	private void set_SellDropAreaView(GameObject value) { }

	[CompilerGenerated]
	private void set_SubTabs(ChosenCompositeButtonView[] value) { }

	[CompilerGenerated]
	private void set_Tabs(ChosenCompositeButtonView[] value) { }

	[CompilerGenerated]
	private void set_TraderShowcaseView(TraderShowcaseView value) { }

	public void SetBonus(float bonus, BonusType bonusType) { }

	public void SetTitle(LocalizedString title) { }

}

