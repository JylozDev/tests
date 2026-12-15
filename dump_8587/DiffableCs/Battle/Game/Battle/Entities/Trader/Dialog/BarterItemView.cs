namespace Game.Battle.Entities.Trader.Dialog;

public class BarterItemView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private InventoryIconView <InventorySlotView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LineAndBackgroundRareView <RareView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <CompositeParent>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private TextLabel<String, String, Boolean> _progressLabel; //Field offset: 0x40

	public private RectTransform CompositeParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryIconView InventorySlotView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PointerButtonView PointerButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LineAndBackgroundRareView RareView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BarterItemView() { }

	[CompilerGenerated]
	public RectTransform get_CompositeParent() { }

	[CompilerGenerated]
	public InventoryIconView get_InventorySlotView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public LineAndBackgroundRareView get_RareView() { }

	[CompilerGenerated]
	private void set_CompositeParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_InventorySlotView(InventoryIconView value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_RareView(LineAndBackgroundRareView value) { }

	public void SetProgress(string inInventoryCount, string requiredCount, bool isEnough) { }

}

