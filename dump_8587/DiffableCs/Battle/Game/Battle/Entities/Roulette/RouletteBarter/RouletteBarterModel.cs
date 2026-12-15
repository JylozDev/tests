namespace Game.Battle.Entities.Roulette.RouletteBarter;

public class RouletteBarterModel
{
	[CompilerGenerated]
	private readonly RecipeScrollerModel <Scroller>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PointerButtonsItemModel <ItemsForTooltipModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<RectTransform> <RecipeRectTransforms>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<PointerButtonView> <Views>k__BackingField; //Field offset: 0x28

	public PointerButtonsItemModel ItemsForTooltipModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RecipeCount
	{
		 get { } //Length: 132
	}

	public List<RectTransform> RecipeRectTransforms
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RecipeScrollerModel Scroller
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<PointerButtonView> Views
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RouletteBarterModel() { }

	[CompilerGenerated]
	public PointerButtonsItemModel get_ItemsForTooltipModel() { }

	public int get_RecipeCount() { }

	[CompilerGenerated]
	public List<RectTransform> get_RecipeRectTransforms() { }

	[CompilerGenerated]
	public RecipeScrollerModel get_Scroller() { }

	[CompilerGenerated]
	public List<PointerButtonView> get_Views() { }

	public RouletteChipDescription GetChipByIndex(int index) { }

	public RouletteChipDescription GetSelectedChipDescription() { }

}

