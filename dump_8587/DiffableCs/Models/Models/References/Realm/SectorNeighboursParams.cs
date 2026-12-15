namespace Models.References.Realm;

[BinarySerializable]
public class SectorNeighboursParams
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<SectorDescription>> <NeighboursLazy>k__BackingField; //Field offset: 0x10

	public IReadOnlyList<SectorDescription> Neighbours
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<SectorDescription>> NeighboursLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SectorNeighboursParams(Lazy<IReadOnlyList`1<SectorDescription>> neighboursLazy) { }

	public IReadOnlyList<SectorDescription> get_Neighbours() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<SectorDescription>> get_NeighboursLazy() { }

}

