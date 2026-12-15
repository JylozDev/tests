namespace Game.Global.Settings;

public class AntialiasingDescription : EnumItem
{
	private static readonly Enum<AntialiasingDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly AntialiasingDescription <Disabled>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly AntialiasingDescription <Smaa>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly AntialiasingDescription <X4>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly AntialiasingDescription <SmaaX4>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly AntialiasingDescription <Taa>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly AntialiasingMode <AntialiasingMode>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly MsaaQuality <MsaaQuality>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <HasDisplayName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <DisplayName>k__BackingField; //Field offset: 0x30

	public AntialiasingMode AntialiasingMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public static AntialiasingDescription Disabled
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ReadOnlyEnum<AntialiasingDescription> Enum
	{
		 get { } //Length: 78
	}

	public bool HasDisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MsaaQuality MsaaQuality
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public static AntialiasingDescription Smaa
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static AntialiasingDescription SmaaX4
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static AntialiasingDescription Taa
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static AntialiasingDescription X4
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static AntialiasingDescription() { }

	private AntialiasingDescription(string id, AntialiasingMode antialiasingMode, MsaaQuality msaaQuality, bool hasDisplayName) { }

	private static string BuildName(AntialiasingMode antialiasingMode, MsaaQuality msaaQuality) { }

	[CompilerGenerated]
	public AntialiasingMode get_AntialiasingMode() { }

	[CompilerGenerated]
	public static AntialiasingDescription get_Disabled() { }

	[CompilerGenerated]
	public string get_DisplayName() { }

	public static ReadOnlyEnum<AntialiasingDescription> get_Enum() { }

	[CompilerGenerated]
	public bool get_HasDisplayName() { }

	[CompilerGenerated]
	public MsaaQuality get_MsaaQuality() { }

	[CompilerGenerated]
	public static AntialiasingDescription get_Smaa() { }

	[CompilerGenerated]
	public static AntialiasingDescription get_SmaaX4() { }

	[CompilerGenerated]
	public static AntialiasingDescription get_Taa() { }

	[CompilerGenerated]
	public static AntialiasingDescription get_X4() { }

	private static string GetAntialiasingModeName(AntialiasingMode antialiasingMode) { }

	private static string GetMsaaQualityName(MsaaQuality msaaQuality) { }

}

