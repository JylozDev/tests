namespace Game.Global.SkinCenter.View;

public class SkinCenterPackPreviewItemView : MonoBehaviour
{
	[SerializeField]
	private Image _lockedBg; //Field offset: 0x20
	[SerializeField]
	private Image _confirmedMark; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _priceText; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private ChosenCompositeButtonView <ButtonView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RarityItem> <RarityGradient>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LoadingView <LoadingView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemCellShineFxView <RevealShineFxView>k__BackingField; //Field offset: 0x50

	public private ChosenCompositeButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadingView LoadingView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RarityItem> RarityGradient
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemCellShineFxView RevealShineFxView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterPackPreviewItemView() { }

	[CompilerGenerated]
	public ChosenCompositeButtonView get_ButtonView() { }

	[CompilerGenerated]
	public LoadingView get_LoadingView() { }

	[CompilerGenerated]
	public EnumStateElement<RarityItem> get_RarityGradient() { }

	[CompilerGenerated]
	public InventoryItemCellShineFxView get_RevealShineFxView() { }

	public void HidePrice() { }

	[CompilerGenerated]
	private void set_ButtonView(ChosenCompositeButtonView value) { }

	[CompilerGenerated]
	private void set_LoadingView(LoadingView value) { }

	[CompilerGenerated]
	private void set_RarityGradient(EnumStateElement<RarityItem> value) { }

	[CompilerGenerated]
	private void set_RevealShineFxView(InventoryItemCellShineFxView value) { }

	public void SetPlacement(Vector2 size, float positionX) { }

	public void SetState(bool locked, bool confirmed) { }

	public void ShowPrice(Money value) { }

}

