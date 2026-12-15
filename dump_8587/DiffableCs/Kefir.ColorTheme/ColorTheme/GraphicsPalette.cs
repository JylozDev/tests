namespace ColorTheme;

[ExecuteAlways]
[HelpURL("https://confluence.i.kefir.games/pages/viewpage.action?pageId=156140887")]
[RequireComponent(typeof(Graphic))]
public class GraphicsPalette : MonoBehaviour
{
	public static bool IsMigrating; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private Graphic <Target>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <PaletteColor>k__BackingField; //Field offset: 0x28

	public private PaletteColor PaletteColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Graphic Target
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GraphicsPalette() { }

	private void Awake() { }

	[CompilerGenerated]
	public PaletteColor get_PaletteColor() { }

	[CompilerGenerated]
	public Graphic get_Target() { }

	[CompilerGenerated]
	private void set_PaletteColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_Target(Graphic value) { }

	public void SetColor(PaletteColor color) { }

	private void TryUpdateColor() { }

}

