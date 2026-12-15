namespace Game.Battle.Trunk.Cargo;

public class CargoInventorySlotView : MonoBehaviour
{
	internal enum CargoSlotState : int
	{
		Unavailable = 0,
		Empty = 1,
		Occupied = 2,
		Hidden = 3,
	}

	[SerializeField]
	private StateElementBase _slotState; //Field offset: 0x20
	[SerializeField]
	private Image _image; //Field offset: 0x28
	[SerializeField]
	private LineAndBackgroundRareView _rareView; //Field offset: 0x30
	[SerializeField]
	private InventoryItemCumulativeView _cumulativeView; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ButtonTake>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RectTransform>k__BackingField; //Field offset: 0x50

	public private ClickButtonView ButtonTake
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

	public private RectTransform RectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoInventorySlotView() { }

	[CompilerGenerated]
	public ClickButtonView get_ButtonTake() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	private void set_ButtonTake(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_RectTransform(RectTransform value) { }

	public void SetCumulativeProgress(int current, int max) { }

	public void SetImage(Sprite sprite) { }

	public void SetIsCumulative(bool isCumulative) { }

	public void SetRarity(RarityItem rarity) { }

	public void SetState(CargoSlotState state) { }

}

