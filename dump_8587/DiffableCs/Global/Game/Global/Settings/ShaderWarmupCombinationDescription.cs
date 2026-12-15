namespace Game.Global.Settings;

public class ShaderWarmupCombinationDescription : EnumItem
{
	private static readonly Enum<ShaderWarmupCombinationDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ShaderWarmupCombinationDescription <ShadowsAdditionalShadowsHBAO>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ShaderWarmupCombinationDescription <ShadowsAdditionalShadows>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly ShaderWarmupCombinationDescription <ShadowsOnly>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly ShaderWarmupCombinationDescription <None>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly ShaderWarmupCombinationDescription <HBAOOnly>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly ShaderWarmupCombinationDescription <ShadowsHBAO>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <Shadows>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <AdditionalShadows>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private readonly bool <HBAO>k__BackingField; //Field offset: 0x22

	public bool AdditionalShadows
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ReadOnlyEnum<ShaderWarmupCombinationDescription> Enum
	{
		 get { } //Length: 78
	}

	public bool HBAO
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ShaderWarmupCombinationDescription HBAOOnly
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ShaderWarmupCombinationDescription None
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public bool Shadows
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ShaderWarmupCombinationDescription ShadowsAdditionalShadows
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ShaderWarmupCombinationDescription ShadowsAdditionalShadowsHBAO
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ShaderWarmupCombinationDescription ShadowsHBAO
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ShaderWarmupCombinationDescription ShadowsOnly
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static ShaderWarmupCombinationDescription() { }

	private ShaderWarmupCombinationDescription(string id, bool shadows, bool additionalShadows, bool hbao) { }

	public static ShaderWarmupCombinationDescription From(bool shadows, bool additionalShadows, bool hbao) { }

	public static ShaderWarmupCombinationDescription From(GameSettingsModel settings, AdvancedGameSettings advancedGameSettings) { }

	[CompilerGenerated]
	public bool get_AdditionalShadows() { }

	public static ReadOnlyEnum<ShaderWarmupCombinationDescription> get_Enum() { }

	[CompilerGenerated]
	public bool get_HBAO() { }

	[CompilerGenerated]
	public static ShaderWarmupCombinationDescription get_HBAOOnly() { }

	[CompilerGenerated]
	public static ShaderWarmupCombinationDescription get_None() { }

	[CompilerGenerated]
	public bool get_Shadows() { }

	[CompilerGenerated]
	public static ShaderWarmupCombinationDescription get_ShadowsAdditionalShadows() { }

	[CompilerGenerated]
	public static ShaderWarmupCombinationDescription get_ShadowsAdditionalShadowsHBAO() { }

	[CompilerGenerated]
	public static ShaderWarmupCombinationDescription get_ShadowsHBAO() { }

	[CompilerGenerated]
	public static ShaderWarmupCombinationDescription get_ShadowsOnly() { }

	public bool Includes(ShaderWarmupCombinationDescription combination) { }

}

