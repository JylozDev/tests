namespace Game.Battle.Ui.Stamina;

public class StaminaBarView : BaseHealthBarView
{
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <LowValuePaletteColor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <NormalValuePaletteColor>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <LowValueBackPaletteColor>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <NormalValueBackPaletteColor>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private CanvasGroup <CanvasGroup>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private GameObject <Container>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Image <ProgressBase>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Image <ProgressBack>k__BackingField; //Field offset: 0x78
	private float _lowValue; //Field offset: 0x80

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

	public private PaletteColor LowValueBackPaletteColor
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

	public private PaletteColor NormalValueBackPaletteColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	private Image ProgressBack
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private Image ProgressBase
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StaminaBarView() { }

	protected virtual void ApplyColor(bool isIncrease) { }

	[CompilerGenerated]
	public CanvasGroup get_CanvasGroup() { }

	[CompilerGenerated]
	public GameObject get_Container() { }

	[CompilerGenerated]
	public PaletteColor get_LowValueBackPaletteColor() { }

	[CompilerGenerated]
	private PaletteColor get_LowValuePaletteColor() { }

	[CompilerGenerated]
	public PaletteColor get_NormalValueBackPaletteColor() { }

	[CompilerGenerated]
	private PaletteColor get_NormalValuePaletteColor() { }

	[CompilerGenerated]
	private Image get_ProgressBack() { }

	[CompilerGenerated]
	private Image get_ProgressBase() { }

	[CompilerGenerated]
	private void set_CanvasGroup(CanvasGroup value) { }

	[CompilerGenerated]
	private void set_Container(GameObject value) { }

	[CompilerGenerated]
	private void set_LowValueBackPaletteColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_LowValuePaletteColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_NormalValueBackPaletteColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_NormalValuePaletteColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_ProgressBack(Image value) { }

	[CompilerGenerated]
	private void set_ProgressBase(Image value) { }

	public void SetLowValue(float lowValue) { }

	protected virtual void SetValue(float current, float target) { }

}

