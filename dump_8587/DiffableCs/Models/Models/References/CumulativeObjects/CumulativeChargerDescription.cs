namespace Models.References.CumulativeObjects;

[BinarySerializable]
public class CumulativeChargerDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <CumulativePoints>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CumulativeItemDescription> <TargetCumulativeItemFunc>k__BackingField; //Field offset: 0x28

	public int CumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CumulativeItemDescription TargetCumulativeItem
	{
		 get { } //Length: 37
	}

	public Func<CumulativeItemDescription> TargetCumulativeItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CumulativeChargerDescription(string id, int index, int cumulativePoints, Func<CumulativeItemDescription> targetCumulativeItemFunc) { }

	[CompilerGenerated]
	public int get_CumulativePoints() { }

	public CumulativeItemDescription get_TargetCumulativeItem() { }

	[CompilerGenerated]
	public Func<CumulativeItemDescription> get_TargetCumulativeItemFunc() { }

}

