namespace Models.References.Builder;

public class PlotGradeDescription : EnumItem
{
	private static readonly Enum<PlotGradeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly PlotGradeDescription <Grade3>k__BackingField; //Field offset: 0x8
	public static readonly PlotGradeDescription StartGrade; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <GridBorderSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PlotSchemeDescription <Scheme>k__BackingField; //Field offset: 0x28

	public static ReadOnlyEnum<PlotGradeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static PlotGradeDescription Grade3
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public int GridBorderSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PlotSchemeDescription Scheme
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static PlotGradeDescription() { }

	private PlotGradeDescription(string id, int gridBorderSize, PlotSchemeDescription scheme) { }

	public static ReadOnlyEnum<PlotGradeDescription> get_Enum() { }

	[CompilerGenerated]
	public static PlotGradeDescription get_Grade3() { }

	[CompilerGenerated]
	public int get_GridBorderSize() { }

	[CompilerGenerated]
	public PlotSchemeDescription get_Scheme() { }

}

