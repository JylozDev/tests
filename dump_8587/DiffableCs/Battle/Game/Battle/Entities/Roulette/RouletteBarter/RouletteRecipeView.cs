namespace Game.Battle.Entities.Roulette.RouletteBarter;

public class RouletteRecipeView : MonoBehaviour
{
	private enum LockState : int
	{
		Unlocked = 0,
		LockedToBuy = 1,
		LockedToSell = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private RouletteBarterItemView <BarterItemView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private InventoryCellsItemView <RewardItemView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private HorizontalLayoutGroup <LayoutGroup>k__BackingField; //Field offset: 0x38
	[EnumInfo(typeof(TransitionType))]
	[SerializeField]
	private EnumStateElement<TransitionType> _selectedState; //Field offset: 0x40
	[EnumInfo(typeof(TransitionType))]
	[SerializeField]
	private EnumStateElement<LockState> _lockedState; //Field offset: 0x48
	[SerializeField]
	private Animation _barterDoneAnimation; //Field offset: 0x50

	public private RouletteBarterItemView BarterItemView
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

	public private HorizontalLayoutGroup LayoutGroup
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

	public RouletteRecipeView() { }

	[CompilerGenerated]
	public RouletteBarterItemView get_BarterItemView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public HorizontalLayoutGroup get_LayoutGroup() { }

	[CompilerGenerated]
	public InventoryCellsItemView get_RewardItemView() { }

	public void PlayDoneAnimation() { }

	[CompilerGenerated]
	private void set_BarterItemView(RouletteBarterItemView value) { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_LayoutGroup(HorizontalLayoutGroup value) { }

	[CompilerGenerated]
	private void set_RewardItemView(InventoryCellsItemView value) { }

	public void SetLocked(bool isLocked, bool isSelling) { }

	public void SetSelected(bool isSelected) { }

}

