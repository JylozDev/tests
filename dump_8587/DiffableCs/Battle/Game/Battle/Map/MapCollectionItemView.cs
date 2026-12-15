namespace Game.Battle.Map;

public class MapCollectionItemView : MonoBehaviour
{
	private const int Ready = 1; //Field offset: 0x0
	private const int Progress = 0; //Field offset: 0x0
	[SerializeField]
	private LineAndBackgroundRareView rareView; //Field offset: 0x20
	[SerializeField]
	private InventoryIconView iconView; //Field offset: 0x28
	[SerializeField]
	private StateGroup progressState; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI progressText; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <ButtonView>k__BackingField; //Field offset: 0x40
	private int _count; //Field offset: 0x48
	private int _maxCount; //Field offset: 0x4C
	private Nullable<RarityItem> _rarity; //Field offset: 0x50
	private Sprite _sprite; //Field offset: 0x58

	public private PointerButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MapCollectionItemView() { }

	[CompilerGenerated]
	public PointerButtonView get_ButtonView() { }

	[CompilerGenerated]
	private void set_ButtonView(PointerButtonView value) { }

	public void SetIcon(Sprite sprite) { }

	public void SetProgress(int count, int maxCount) { }

	public void SetRarity(RarityItem rarity) { }

}

