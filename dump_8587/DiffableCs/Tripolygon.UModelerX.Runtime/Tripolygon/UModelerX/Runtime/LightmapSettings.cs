namespace Tripolygon.UModelerX.Runtime;

[Priority(40)]
[UMPropertyGroup("UModelerX", Category = "Lightmap")]
[UMSettings]
public static class LightmapSettings
{
	private static readonly PropertiesObject obj; //Field offset: 0x0
	private static bool autoGenerateLightmapUV; //Field offset: 0x8
	private static float angleError; //Field offset: 0xC
	private static float areaError; //Field offset: 0x10
	private static float hardAngle; //Field offset: 0x14
	private static float packMargin; //Field offset: 0x18
	[CompilerGenerated]
	private static PropertyChangedEventHandler PropertyChanged; //Field offset: 0x20

	public static event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	[UMProperty(DisplayName = "UnwrapParam Angle Error", DefaultValue = 0.08)]
	[ValidationRange(0, 1)]
	public static float AngleError
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[UMProperty(DisplayName = "UnwrapParam Area Error", DefaultValue = 0.15)]
	[ValidationRange(0, 1)]
	public static float AreaError
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[UMProperty(DefaultValue = False)]
	public static bool AutoGenerateLightmapUV
	{
		 get { } //Length: 79
		 set { } //Length: 150
	}

	[UMProperty(DisplayName = "UnwrapParam Hard Angle Error", DefaultValue = 88)]
	[ValidationRange(0, 180)]
	public static float HardAngle
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[UMProperty(DisplayName = "UnwrapParam Pack Margin Error", DefaultValue = 0.00390625)]
	[ValidationRange(0, 64)]
	public static float PackMargin
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	private static LightmapSettings() { }

	[CompilerGenerated]
	public static void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public static float get_AngleError() { }

	public static float get_AreaError() { }

	public static bool get_AutoGenerateLightmapUV() { }

	public static float get_HardAngle() { }

	public static float get_PackMargin() { }

	private static void InvokePropertyChangedEvent(string propertyName) { }

	[CompilerGenerated]
	public static void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public static void set_AngleError(float value) { }

	public static void set_AreaError(float value) { }

	public static void set_AutoGenerateLightmapUV(bool value) { }

	public static void set_HardAngle(float value) { }

	public static void set_PackMargin(float value) { }

}

