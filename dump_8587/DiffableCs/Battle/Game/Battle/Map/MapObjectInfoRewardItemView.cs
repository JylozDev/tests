namespace Game.Battle.Map;

public class MapObjectInfoRewardItemView : MonoBehaviour
{
	internal enum RewardSize : int
	{
		Narrow = 0,
		Wide = 1,
	}

	[SerializeField]
	private InventoryItemRareView _inventoryItemRareView; //Field offset: 0x20
	[SerializeField]
	private Image _icon; //Field offset: 0x28
	[SerializeField]
	private StateElementBase _sizeState; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RectTransform>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x40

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

	public MapObjectInfoRewardItemView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_RectTransform(RectTransform value) { }

	public void SetData(Sprite sprite, RarityItem rarity, RewardSize rewardSize) { }

}

