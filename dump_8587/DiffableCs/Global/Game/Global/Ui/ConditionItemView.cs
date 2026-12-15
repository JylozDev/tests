namespace Game.Global.UI;

public class ConditionItemView : MonoBehaviour
{
	[SerializeField]
	private InventoryIconView _icon; //Field offset: 0x20
	[SerializeField]
	private LineAndBackgroundRareView _rare; //Field offset: 0x28
	[SerializeField]
	private StateElementBase _hasItemCondition; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x38

	public private PointerButtonView PointerButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ConditionItemView() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	public void Set(Sprite sprite, RarityItem rarity, int hasCount, int needCount) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

}

