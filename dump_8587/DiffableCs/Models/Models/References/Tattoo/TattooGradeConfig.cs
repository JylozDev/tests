namespace Models.References.Tattoo;

[BinarySerializable]
public class TattooGradeConfig
{
	[CompilerGenerated]
	private readonly int <MaxGradesCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <DefaultGrade>k__BackingField; //Field offset: 0x14

	public int DefaultGrade
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxGradesCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public TattooGradeConfig(int maxGradesCount, int defaultGrade) { }

	[CompilerGenerated]
	public int get_DefaultGrade() { }

	[CompilerGenerated]
	public int get_MaxGradesCount() { }

}

