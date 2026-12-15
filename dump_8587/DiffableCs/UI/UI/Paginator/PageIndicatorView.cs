namespace UI.Paginator;

public class PageIndicatorView : MonoBehaviour
{
	internal enum PageIndicatorState : int
	{
		Inactive = 0,
		Selected = 1,
		Edge = 2,
	}

	[SerializeField]
	private StateGroup indicatorStateGroup; //Field offset: 0x20
	[SerializeField]
	private Image _image; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ButtonView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private int <Index>k__BackingField; //Field offset: 0x38

	public float Alpha
	{
		 get { } //Length: 52
	}

	public private ClickButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public PageIndicatorView() { }

	public float get_Alpha() { }

	[CompilerGenerated]
	public ClickButtonView get_ButtonView() { }

	[CompilerGenerated]
	public int get_Index() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_ButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Index(int value) { }

	public void SetActive(bool isActive) { }

	public void SetAlpha(float alpha) { }

	public void SetIndex(int index) { }

	public void SetState(PageIndicatorState state) { }

}

