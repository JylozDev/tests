namespace Models.References.Realm;

[BinarySerializable]
public class SectorNeighboursWithParams
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public IReadOnlyList<SectorDescription> neighbours; //Field offset: 0x10
		public SectorDescription sector; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal IReadOnlyList<SectorDescription> <New>b__0() { }

		internal SectorDescription <New>b__1() { }

	}

	[CompilerGenerated]
	private readonly Func<SectorDescription> <SectorFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SectorNeighboursParams <SectorNeighboursParams>k__BackingField; //Field offset: 0x18

	public SectorDescription Sector
	{
		 get { } //Length: 37
	}

	public Func<SectorDescription> SectorFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SectorNeighboursParams SectorNeighboursParams
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SectorNeighboursWithParams(Func<SectorDescription> sectorFunc, SectorNeighboursParams sectorNeighboursParams) { }

	public SectorDescription get_Sector() { }

	[CompilerGenerated]
	public Func<SectorDescription> get_SectorFunc() { }

	[CompilerGenerated]
	public SectorNeighboursParams get_SectorNeighboursParams() { }

	public static SectorNeighboursWithParams New(SectorDescription sector, IReadOnlyList<SectorDescription> neighbours) { }

}

