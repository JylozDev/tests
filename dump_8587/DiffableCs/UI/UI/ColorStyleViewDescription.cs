namespace UI;

[CreateAssetMenu(fileName = "ColorStyleViewDescription", menuName = "ScriptableObjects/ColorStyles/ColorStyle")]
public class ColorStyleViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <Primary>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <Secondary>k__BackingField; //Field offset: 0x20

	public private PaletteColor Primary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor Secondary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ColorStyleViewDescription() { }

	[CompilerGenerated]
	public PaletteColor get_Primary() { }

	[CompilerGenerated]
	public PaletteColor get_Secondary() { }

	[CompilerGenerated]
	private void set_Primary(PaletteColor value) { }

	[CompilerGenerated]
	private void set_Secondary(PaletteColor value) { }

}

