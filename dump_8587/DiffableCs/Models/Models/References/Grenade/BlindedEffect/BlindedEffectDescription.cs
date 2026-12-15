namespace Models.References.Grenade.BlindedEffect;

public class BlindedEffectDescription : EnumItem
{
	private static readonly Enum<BlindedEffectDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BlindedEffectDescription <Blind0>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BlindedEffectDescription <Blind1>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <Radius>k__BackingField; //Field offset: 0x20

	public static BlindedEffectDescription Blind0
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BlindedEffectDescription Blind1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<BlindedEffectDescription> Enum
	{
		 get { } //Length: 78
	}

	public float Radius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	private static BlindedEffectDescription() { }

	private BlindedEffectDescription(string id, float radius) { }

	[CompilerGenerated]
	public static BlindedEffectDescription get_Blind0() { }

	[CompilerGenerated]
	public static BlindedEffectDescription get_Blind1() { }

	public static ReadOnlyEnum<BlindedEffectDescription> get_Enum() { }

	[CompilerGenerated]
	public float get_Radius() { }

	public static BlindedEffectDescription GetBlindedEffect(float radius) { }

}

