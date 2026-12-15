namespace Game.Battle.Entities.Trader.Dialog;

public class BarterRecipeView : MonoBehaviour
{
	private enum Recipe : int
	{
		Incomplete = 0,
		Done = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private List<BarterItemView> <BarterItemViews>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private InventoryCellsItemView <RewardItemView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <BarterRecipeTitle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x38
	[EnumInfo(typeof(TransitionType))]
	[SerializeField]
	private EnumStateElement<TransitionType> _selectedState; //Field offset: 0x40
	[EnumInfo(typeof(Recipe))]
	[SerializeField]
	private EnumStateElement<Recipe> _recipeState; //Field offset: 0x48
	[SerializeField]
	private Animation _barterDoneAnimation; //Field offset: 0x50

	public private List<BarterItemView> BarterItemViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent BarterRecipeTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryCellsItemView RewardItemView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BarterRecipeView() { }

	[CompilerGenerated]
	public List<BarterItemView> get_BarterItemViews() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_BarterRecipeTitle() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public InventoryCellsItemView get_RewardItemView() { }

	public void PlayDoneAnimation() { }

	[CompilerGenerated]
	private void set_BarterItemViews(List<BarterItemView> value) { }

	[CompilerGenerated]
	private void set_BarterRecipeTitle(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_RewardItemView(InventoryCellsItemView value) { }

	public void SetRecipeComplete(bool isComplete) { }

	public void SetSelected(bool isSelected) { }

}

