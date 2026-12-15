namespace Game.Battle.Ui.Aim;

public class AmmoBarView : BaseHealthBarView
{
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <LowValuePaletteColor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <NormalValuePaletteColor>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Image <ProgressBar>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private CanvasGroup <CanvasGroup>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private GameObject <Container>k__BackingField; //Field offset: 0x60
	private float _lowValue; //Field offset: 0x68

	public private CanvasGroup CanvasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject Container
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private PaletteColor LowValuePaletteColor
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private PaletteColor NormalValuePaletteColor
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private Image ProgressBar
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AmmoBarView() { }

	protected virtual void ApplyColor(bool isIncrease) { }

	[CompilerGenerated]
	public CanvasGroup get_CanvasGroup() { }

	[CompilerGenerated]
	public GameObject get_Container() { }

	[CompilerGenerated]
	private PaletteColor get_LowValuePaletteColor() { }

	[CompilerGenerated]
	private PaletteColor get_NormalValuePaletteColor() { }

	[CompilerGenerated]
	private Image get_ProgressBar() { }

	[CompilerGenerated]
	private void set_CanvasGroup(CanvasGroup value) { }

	[CompilerGenerated]
	private void set_Container(GameObject value) { }

	[CompilerGenerated]
	private void set_LowValuePaletteColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_NormalValuePaletteColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_ProgressBar(Image value) { }

	public void SetLowValue(float lowValue) { }

	protected virtual void SetValue(float current, float target) { }

}

