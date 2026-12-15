namespace Models.References.Physics;

[BinarySerializable]
public class PhysicsHullShapesDescription
{
	private HullShapeData _hull; //Field offset: 0x10

	public HullShapeData Hull
	{
		 get { } //Length: 5
	}

	public PhysicsHullShapesDescription(HullShapeData hull) { }

	public HullShapeData get_Hull() { }

}

