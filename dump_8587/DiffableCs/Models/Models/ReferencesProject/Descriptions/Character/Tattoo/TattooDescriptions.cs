namespace Models.ReferencesProject.Descriptions.Character.Tattoo;

public static class TattooDescriptions
{
	private static readonly Enum<TattooDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly TattooDescription <NoTattoo>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly TattooDescription <Set0>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<TattooDescription> Enum
	{
		 get { } //Length: 78
	}

	public static TattooDescription NoTattoo
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static TattooDescription Set0
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static TattooDescriptions() { }

	public static ReadOnlyEnum<TattooDescription> get_Enum() { }

	[CompilerGenerated]
	public static TattooDescription get_NoTattoo() { }

	[CompilerGenerated]
	public static TattooDescription get_Set0() { }

	private static TattooDescription New(string id, bool isAvailable, bool isHidden, IReadOnlyList<Int32> gradeImprisonmentYears, bool noTattoo = false) { }

}

