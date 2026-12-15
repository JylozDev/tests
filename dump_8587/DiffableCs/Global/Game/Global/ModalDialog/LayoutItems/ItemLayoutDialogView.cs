namespace Game.Global.ModalDialog.LayoutItems;

public class ItemLayoutDialogView : MonoBehaviour, IComponentContent
{
	[SerializeField]
	private Image _icon; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _price; //Field offset: 0x28
	[SerializeField]
	private LoadingView _loadingView; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RarityItem> <Rarity>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ModalLayoutItemSize> <Size>k__BackingField; //Field offset: 0x40

	public private EnumStateElement<RarityItem> Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 87
	}

	public private EnumStateElement<ModalLayoutItemSize> Size
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ItemLayoutDialogView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public EnumStateElement<RarityItem> get_Rarity() { }

	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	public EnumStateElement<ModalLayoutItemSize> get_Size() { }

	[CompilerGenerated]
	private void set_Rarity(EnumStateElement<RarityItem> value) { }

	[CompilerGenerated]
	private void set_Size(EnumStateElement<ModalLayoutItemSize> value) { }

	public void SetIcon(Sprite icon) { }

	public void SetLoading() { }

	public void SetPrice(Nullable<Money> money) { }

	public void SetVisualPlacement(Vector2 sizeDelta, Vector2 pivot, Vector2 anchoredPosition) { }

}

