namespace Game.MainMenu.FutureUpdates;

public class FutureUpdatesDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <LeftButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <RightButton>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CloseButton>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private ScrollRect _scroll; //Field offset: 0x38
	[SerializeField]
	private HorizontalLayoutGroup _layout; //Field offset: 0x40
	[CompilerGenerated]
	private float <PanelStep>k__BackingField; //Field offset: 0x48

	public private CompositeButtonView CloseButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RectTransform Container
	{
		 get { } //Length: 27
	}

	public private CompositeButtonView LeftButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float PanelStep
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private CompositeButtonView RightButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public float ScrollableWidth
	{
		 get { } //Length: 163
	}

	public float ScrollOffset
	{
		 get { } //Length: 63
		 set { } //Length: 164
	}

	public FutureUpdatesDialogView() { }

	[CompilerGenerated]
	public CompositeButtonView get_CloseButton() { }

	public RectTransform get_Container() { }

	[CompilerGenerated]
	public CompositeButtonView get_LeftButton() { }

	[CompilerGenerated]
	public float get_PanelStep() { }

	[CompilerGenerated]
	public CompositeButtonView get_RightButton() { }

	public float get_ScrollableWidth() { }

	public float get_ScrollOffset() { }

	[CompilerGenerated]
	private void set_CloseButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_LeftButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_PanelStep(float value) { }

	[CompilerGenerated]
	private void set_RightButton(CompositeButtonView value) { }

	public void set_ScrollOffset(float value) { }

	public void SetPanelWidth(float width) { }

}

