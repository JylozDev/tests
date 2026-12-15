namespace Models.Models.RealmsListSerializer;

public struct RegionRealmsListItem
{
	public int Id; //Field offset: 0x0
	public int NameFirstWordIndex; //Field offset: 0x4
	public int NameSecondWordIndex; //Field offset: 0x8
	public RealmOccupancy Occupancy; //Field offset: 0xC
	public long StartTs; //Field offset: 0x10
	public RealmVersion Version; //Field offset: 0x18

}

