namespace Models.Models.DoorBreakableColliderPositions;

[DefaultMember("Item")]
public class DoorBreakableColliderPositionsModel
{
	private readonly Dictionary<Int32, Vector3> _values; //Field offset: 0x10

	public Vector3 Item
	{
		 get { } //Length: 122
	}

	public DoorBreakableColliderPositionsModel(Dictionary<Int32, Vector3> values) { }

	public Vector3 get_Item(int index) { }

}

