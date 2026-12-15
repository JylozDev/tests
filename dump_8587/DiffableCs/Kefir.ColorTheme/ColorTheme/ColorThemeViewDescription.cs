namespace ColorTheme;

[HelpURL("https://confluence.i.kefir.games/pages/viewpage.action?pageId=156140887")]
public class ColorThemeViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private static Action Changed; //Field offset: 0x0
	private static ColorThemeViewDescription _instance; //Field offset: 0x8
	[SerializeField]
	private List<ColorData> _colors; //Field offset: 0x18
	private readonly Dictionary<String, ColorData> _colorsByGuids; //Field offset: 0x20
	private readonly Dictionary<String, ColorData> _colorsByNames; //Field offset: 0x28

	public static event Action Changed
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public ValueCollection<String, ColorData> ColorsByGuild
	{
		 get { } //Length: 68
	}

	public ValueCollection<String, ColorData> ColorsByNames
	{
		 get { } //Length: 68
	}

	public ColorThemeViewDescription() { }

	[CompilerGenerated]
	public static void add_Changed(Action value) { }

	public ValueCollection<String, ColorData> get_ColorsByGuild() { }

	public ValueCollection<String, ColorData> get_ColorsByNames() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public static void remove_Changed(Action value) { }

	public bool TryGetColorByGuid(string guid, out Color color) { }

	public bool TryGetColorByName(string name, out Color color) { }

	public static bool TryGetInstance(out ColorThemeViewDescription instance) { }

}

