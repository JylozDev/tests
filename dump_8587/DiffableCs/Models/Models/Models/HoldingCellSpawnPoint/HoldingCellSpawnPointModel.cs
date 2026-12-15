namespace Models.Models.HoldingCellSpawnPoint;

public class HoldingCellSpawnPointModel
{
	private readonly ReadOnlyMemory<OrientedPoint> _points; //Field offset: 0x10
	private int _nextIndex; //Field offset: 0x20

	public HoldingCellSpawnPointModel(ReadOnlyMemory<OrientedPoint> points) { }

	public OrientedPoint GetNextPoint() { }

}

