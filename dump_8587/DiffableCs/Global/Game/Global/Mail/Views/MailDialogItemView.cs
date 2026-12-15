namespace Game.Global.Mail.Views;

public class MailDialogItemView : MonoBehaviour
{
	internal enum IconSizeState : int
	{
		Small = 0,
		Normal = 1,
		Big = 2,
	}

	internal enum SizeState : int
	{
		Size1x1 = 0,
		Size2x1 = 1,
	}

	[SerializeField]
	private ImageExtend _icon; //Field offset: 0x20
	[SerializeField]
	private GraphicsPalette _iconPalette; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LineAndBackgroundRareView <Rarity>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemCountView <Count>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ReceivedState> <ReceivedStateValue>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<SizeState> <SizeStateValue>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<IconSizeState> <IconSizeStateValue>k__BackingField; //Field offset: 0x58
	private Nullable<Boolean> _enabled; //Field offset: 0x60
	private PaletteColor _paletteColor; //Field offset: 0x68

	public private InventoryItemCountView Count
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<IconSizeState> IconSizeStateValue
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

	public private LineAndBackgroundRareView Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ReceivedState> ReceivedStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<SizeState> SizeStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MailDialogItemView() { }

	[CompilerGenerated]
	public InventoryItemCountView get_Count() { }

	[CompilerGenerated]
	public EnumStateElement<IconSizeState> get_IconSizeStateValue() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	public LineAndBackgroundRareView get_Rarity() { }

	[CompilerGenerated]
	public EnumStateElement<ReceivedState> get_ReceivedStateValue() { }

	[CompilerGenerated]
	public EnumStateElement<SizeState> get_SizeStateValue() { }

	[CompilerGenerated]
	private void set_Count(InventoryItemCountView value) { }

	[CompilerGenerated]
	private void set_IconSizeStateValue(EnumStateElement<IconSizeState> value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_Rarity(LineAndBackgroundRareView value) { }

	[CompilerGenerated]
	private void set_ReceivedStateValue(EnumStateElement<ReceivedState> value) { }

	[CompilerGenerated]
	private void set_SizeStateValue(EnumStateElement<SizeState> value) { }

	public void SetEmpty() { }

	public void SetIcon(Sprite sprite, PaletteColor paletteColor) { }

	private void UpdateEnabled(bool value) { }

}

