namespace UI;

public class HoldPointerButtonView : PointerButtonView
{
	[SerializeField]
	private LocalizeStringEvent _text; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private float <HoldTime>k__BackingField; //Field offset: 0x80
	[SerializeField]
	private SlicedFilledImage _image; //Field offset: 0x88
	private bool _manualControl; //Field offset: 0x90

	public float HoldProgress
	{
		 get { } //Length: 68
	}

	public private float HoldTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public bool IsHoldingClick
	{
		 get { } //Length: 81
	}

	private bool IsHoldingTouch
	{
		private get { } //Length: 23
	}

	public HoldPointerButtonView() { }

	public void ClearProgress() { }

	public float get_HoldProgress() { }

	[CompilerGenerated]
	public float get_HoldTime() { }

	public bool get_IsHoldingClick() { }

	private bool get_IsHoldingTouch() { }

	[CompilerGenerated]
	private void set_HoldTime(float value) { }

	public void SetActiveHolder(bool value) { }

	public void SetProgress(float progress) { }

	public void SetText(LocalizedString text) { }

	public void SimulatePointerDown() { }

	public void SimulatePointerUp() { }

	private void Update() { }

}

