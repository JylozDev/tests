namespace Models.References.GlobalProgression;

[BinarySerializable]
public class ImprisonmentAwardSetDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<TattooDescription> <TattooDescriptionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<ImprisonmentAwardSectionDescription> <SectionsList>k__BackingField; //Field offset: 0x28

	public IReadOnlyList<ImprisonmentAwardSectionDescription> SectionsList
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TattooDescription TattooDescription
	{
		 get { } //Length: 37
	}

	public Func<TattooDescription> TattooDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ImprisonmentAwardSetDescription(string id, int index, IReadOnlyList<ImprisonmentAwardSectionDescription> sectionsList, Func<TattooDescription> tattooDescriptionFunc) { }

	[CompilerGenerated]
	public IReadOnlyList<ImprisonmentAwardSectionDescription> get_SectionsList() { }

	public TattooDescription get_TattooDescription() { }

	[CompilerGenerated]
	public Func<TattooDescription> get_TattooDescriptionFunc() { }

}

