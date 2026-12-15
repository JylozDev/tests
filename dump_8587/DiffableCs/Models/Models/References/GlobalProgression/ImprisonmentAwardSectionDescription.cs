namespace Models.References.GlobalProgression;

[BinarySerializable]
public class ImprisonmentAwardSectionDescription
{
	[CompilerGenerated]
	private readonly int <RequiredImprisonmentYears>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<ImprisonmentAwardItemDescription> <ItemsList>k__BackingField; //Field offset: 0x18

	public IReadOnlyList<ImprisonmentAwardItemDescription> ItemsList
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RequiredImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public ImprisonmentAwardSectionDescription(int requiredImprisonmentYears, IReadOnlyList<ImprisonmentAwardItemDescription> itemsList) { }

	[CompilerGenerated]
	public IReadOnlyList<ImprisonmentAwardItemDescription> get_ItemsList() { }

	[CompilerGenerated]
	public int get_RequiredImprisonmentYears() { }

}

