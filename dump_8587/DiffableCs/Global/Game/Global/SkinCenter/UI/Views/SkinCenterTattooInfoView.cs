namespace Game.Global.SkinCenter.UI.Views;

public class SkinCenterTattooInfoView : SkinCenterContainerView
{
	[SerializeField]
	private SkinCenterContainerView _descriptionContainer; //Field offset: 0x38
	[SerializeField]
	private TextLabel<Int32, Int32> _description; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <ClothesToggle>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <TattooSetToggle>k__BackingField; //Field offset: 0x50

	public private ToggleStateView ClothesToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ToggleStateView TattooSetToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterTattooInfoView() { }

	[CompilerGenerated]
	public ToggleStateView get_ClothesToggle() { }

	[CompilerGenerated]
	public ToggleStateView get_TattooSetToggle() { }

	public void HideDescription() { }

	[CompilerGenerated]
	private void set_ClothesToggle(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_TattooSetToggle(ToggleStateView value) { }

	public void ShowDescription(int ownedCount, int maxCount) { }

}

