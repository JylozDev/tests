namespace Tripolygon.UModelerX.Runtime;

[Priority(30)]
[UMPropertyGroup("UModelerX", Category = "Rigging")]
[UMSettings]
public static class RiggingSettings
{
	private static readonly PropertiesObject obj; //Field offset: 0x0
	private static Color riggingBoneColor; //Field offset: 0x8
	private static Color riggingSelectedBoneColor; //Field offset: 0x18
	private static Color riggingWeightLowColor; //Field offset: 0x28
	private static Color riggingWeightHighColor; //Field offset: 0x38
	private static Color riggingWeightBrushColor; //Field offset: 0x48
	private static bool riggingWeightRGBColor; //Field offset: 0x58
	[CompilerGenerated]
	private static PropertyChangedEventHandler PropertyChanged; //Field offset: 0x60

	public static event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#0000ff", OtherKey = "UModelerX.Ed Mesh.RiggingBoneColor")]
	public static Color RiggingBoneColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#ffff00", OtherKey = "UModelerX.Ed Mesh.RiggingSelectedBoneColor")]
	public static Color RiggingSelectedBoneColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#0000ff", OtherKey = "UModelerX.Ed Mesh.RiggingWeightBrushColor")]
	public static Color RiggingWeightBrushColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#FFFFFFFF", OtherKey = "UModelerX.Ed Mesh.RiggingWeightHighColor")]
	public static Color RiggingWeightHighColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#000000E6", OtherKey = "UModelerX.Ed Mesh.RiggingWeightLowColor")]
	public static Color RiggingWeightLowColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Rigging Weight RGB Color", DefaultValue = "true", OtherKey = "UModelerX.Ed Mesh.RiggingWeightRGBColor")]
	public static bool RiggingWeightRGBColor
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	private static RiggingSettings() { }

	[CompilerGenerated]
	public static void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public static Color get_RiggingBoneColor() { }

	public static Color get_RiggingSelectedBoneColor() { }

	public static Color get_RiggingWeightBrushColor() { }

	public static Color get_RiggingWeightHighColor() { }

	public static Color get_RiggingWeightLowColor() { }

	public static bool get_RiggingWeightRGBColor() { }

	private static void InvokePropertyChangedEvent(string propertyName) { }

	[CompilerGenerated]
	public static void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public static void set_RiggingBoneColor(Color value) { }

	public static void set_RiggingSelectedBoneColor(Color value) { }

	public static void set_RiggingWeightBrushColor(Color value) { }

	public static void set_RiggingWeightHighColor(Color value) { }

	public static void set_RiggingWeightLowColor(Color value) { }

	public static void set_RiggingWeightRGBColor(bool value) { }

}

