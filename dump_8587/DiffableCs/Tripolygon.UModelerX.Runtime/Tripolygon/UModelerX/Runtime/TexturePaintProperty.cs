namespace Tripolygon.UModelerX.Runtime;

[UMPropertyGroup]
public class TexturePaintProperty : INotifyPropertyChanged, ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal string <.cctor>b__48_0(TexturePaintProperty item) { }

		internal string <.cctor>b__48_1(TexturePaintProperty item) { }

		internal string <.cctor>b__48_2(TexturePaintProperty item) { }

	}

	public static List<TexturePaintProperty> DefaultValue; //Field offset: 0x0
	public static List<TexturePaintProperty> WhiteValue; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly IReadOnlyDictionary<String, TexturePaintProperty> <DefaultProperties>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly IReadOnlyDictionary<String, TexturePaintProperty> <WhiteProperties>k__BackingField; //Field offset: 0x18
	private static List<TexturePaintProperty> brushValue; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly IReadOnlyDictionary<String, TexturePaintProperty> <BrushProperties>k__BackingField; //Field offset: 0x28
	private readonly PropertiesObject obj; //Field offset: 0x10
	public string channel; //Field offset: 0x18
	[SerializeField]
	private bool active; //Field offset: 0x20
	public Color color; //Field offset: 0x24
	public float value; //Field offset: 0x34
	public Texture filltexture; //Field offset: 0x38
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x40

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public static IReadOnlyDictionary<String, TexturePaintProperty> BrushProperties
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static List<TexturePaintProperty> BrushValue
	{
		 get { } //Length: 703
	}

	[AffectsSceneView]
	[UMProperty(Category = "ColorChannel")]
	public Color Color
	{
		 get { } //Length: 11
		 set { } //Length: 122
	}

	public static IReadOnlyDictionary<String, TexturePaintProperty> DefaultProperties
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Texture", Category = "Texture")]
	public Texture FillTexture
	{
		 get { } //Length: 5
		 set { } //Length: 112
	}

	public bool IsActive
	{
		 get { } //Length: 5
		 set { } //Length: 113
	}

	[AffectsSceneView]
	[ColorIntensityEditor]
	[UMProperty(Category = "AlphaChannel")]
	[ValidationRange(0, 1)]
	public float Value
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	public static IReadOnlyDictionary<String, TexturePaintProperty> WhiteProperties
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static TexturePaintProperty() { }

	public TexturePaintProperty() { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public TexturePaintProperty Clone() { }

	internal void Deserialize(string channel, bool active, Color32 color, float value, Texture texture) { }

	public static void EnableChannel(string name) { }

	public static TexturePaintProperty Find(IList<TexturePaintProperty> properties, string name, bool create) { }

	[CompilerGenerated]
	public static IReadOnlyDictionary<String, TexturePaintProperty> get_BrushProperties() { }

	public static List<TexturePaintProperty> get_BrushValue() { }

	public Color get_Color() { }

	[CompilerGenerated]
	public static IReadOnlyDictionary<String, TexturePaintProperty> get_DefaultProperties() { }

	public Texture get_FillTexture() { }

	public bool get_IsActive() { }

	public float get_Value() { }

	[CompilerGenerated]
	public static IReadOnlyDictionary<String, TexturePaintProperty> get_WhiteProperties() { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void set_Color(Color value) { }

	public void set_FillTexture(Texture value) { }

	public void set_IsActive(bool value) { }

	public void set_Value(float value) { }

	public static void SetActive(IList<TexturePaintProperty> properties, string name, bool active) { }

	public static void SetChannel(IList<TexturePaintProperty> properties, string name, object value) { }

	public static void SetValue(IList<TexturePaintProperty> properties, string name, Texture texture) { }

	public static void SetValue(IList<TexturePaintProperty> properties, string name, float value) { }

	public static void SetValue(IList<TexturePaintProperty> properties, string name, Color color) { }

	private override object System.ICloneable.Clone() { }

}

