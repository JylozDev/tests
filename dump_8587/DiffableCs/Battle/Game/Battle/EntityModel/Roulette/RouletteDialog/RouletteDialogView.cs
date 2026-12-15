namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogView : MonoBehaviour
{
	internal enum State : int
	{
		Idle = 0,
		Inventory = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CloseButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <InventoryButton>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <RevokeAllBetsButton>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <InventoryIndicatorView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Animation <InventoryIndicatorAnimation>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TMP_Text <BetsTimeLeft>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <Phase>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<State> <DialogState>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerSceneView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private RouletteSelectionView <EmptySelectionView>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Transform <SelectionsContainer>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <TotalBetText>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ListOfBetsContainer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <ListOfBetsTitle>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <ListOfBets>k__BackingField; //Field offset: 0x90

	public private TMP_Text BetsTimeLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView CloseButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<State> DialogState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RouletteSelectionView EmptySelectionView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView InventoryButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Animation InventoryIndicatorAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NewContentIndicatorView InventoryIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI ListOfBets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject ListOfBetsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private TextLabel<Int32, Int32> ListOfBetsTitle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StateElementBase Phase
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PointerButtonView PointerSceneView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView RevokeAllBetsButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform SelectionsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI TotalBetText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RouletteDialogView() { }

	[CompilerGenerated]
	public TMP_Text get_BetsTimeLeft() { }

	[CompilerGenerated]
	public CompositeButtonView get_CloseButton() { }

	[CompilerGenerated]
	public EnumStateElement<State> get_DialogState() { }

	[CompilerGenerated]
	public RouletteSelectionView get_EmptySelectionView() { }

	[CompilerGenerated]
	public CompositeButtonView get_InventoryButton() { }

	[CompilerGenerated]
	public Animation get_InventoryIndicatorAnimation() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_InventoryIndicatorView() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_ListOfBets() { }

	[CompilerGenerated]
	public GameObject get_ListOfBetsContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_ListOfBetsTitle() { }

	[CompilerGenerated]
	public StateElementBase get_Phase() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerSceneView() { }

	[CompilerGenerated]
	public CompositeButtonView get_RevokeAllBetsButton() { }

	[CompilerGenerated]
	public Transform get_SelectionsContainer() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_TotalBetText() { }

	[CompilerGenerated]
	private void set_BetsTimeLeft(TMP_Text value) { }

	[CompilerGenerated]
	private void set_CloseButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_DialogState(EnumStateElement<State> value) { }

	[CompilerGenerated]
	private void set_EmptySelectionView(RouletteSelectionView value) { }

	[CompilerGenerated]
	private void set_InventoryButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_InventoryIndicatorAnimation(Animation value) { }

	[CompilerGenerated]
	private void set_InventoryIndicatorView(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_ListOfBets(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_ListOfBetsContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_ListOfBetsTitle(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_Phase(StateElementBase value) { }

	[CompilerGenerated]
	private void set_PointerSceneView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_RevokeAllBetsButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_SelectionsContainer(Transform value) { }

	[CompilerGenerated]
	private void set_TotalBetText(TextMeshProUGUI value) { }

}

