namespace Game.Global.Settings;

public class GrassVisibleDistanceDescription : EnumItem
{
	private static readonly Enum<GrassVisibleDistanceDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly GrassVisibleDistanceDescription <Low>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly GrassVisibleDistanceDescription <Medium>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly GrassVisibleDistanceDescription <High>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <Distance>k__BackingField; //Field offset: 0x20

	public float Distance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public static ReadOnlyEnum<GrassVisibleDistanceDescription> Enum
	{
		 get { } //Length: 78
	}

	public static GrassVisibleDistanceDescription High
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static GrassVisibleDistanceDescription Low
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static GrassVisibleDistanceDescription Medium
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static GrassVisibleDistanceDescription() { }

	private GrassVisibleDistanceDescription(string id, float distance) { }

	[CompilerGenerated]
	public float get_Distance() { }

	public static ReadOnlyEnum<GrassVisibleDistanceDescription> get_Enum() { }

	[CompilerGenerated]
	public static GrassVisibleDistanceDescription get_High() { }

	[CompilerGenerated]
	public static GrassVisibleDistanceDescription get_Low() { }

	[CompilerGenerated]
	public static GrassVisibleDistanceDescription get_Medium() { }

}

