namespace Models.References.Tattoo;

[BinarySerializable]
public class TattooDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <GradeImprisonmentYears>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsAvailable>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private readonly bool <NoTattoo>k__BackingField; //Field offset: 0x2A

	public IReadOnlyList<Int32> GradeImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxGrade
	{
		 get { } //Length: 70
	}

	public bool NoTattoo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TattooDescription(string id, int index, bool isAvailable, bool isHidden, IReadOnlyList<Int32> gradeImprisonmentYears, bool noTattoo) { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_GradeImprisonmentYears() { }

	[CompilerGenerated]
	public bool get_IsAvailable() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	public int get_MaxGrade() { }

	[CompilerGenerated]
	public bool get_NoTattoo() { }

}

