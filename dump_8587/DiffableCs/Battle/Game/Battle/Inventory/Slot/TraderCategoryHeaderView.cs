namespace Game.Battle.Inventory.Slot;

public class TraderCategoryHeaderView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ButtonView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private StateGroup _lockedState; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _text; //Field offset: 0x30
	private RectTransform _rectTransform; //Field offset: 0x38

	public private CompositeButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RectTransform GetRectTransform
	{
		 get { } //Length: 138
	}

	public TraderCategoryHeaderView() { }

	public void Activate(LocalizedString title, bool isLocked) { }

	[CompilerGenerated]
	public CompositeButtonView get_ButtonView() { }

	public RectTransform get_GetRectTransform() { }

	[CompilerGenerated]
	private void set_ButtonView(CompositeButtonView value) { }

}

