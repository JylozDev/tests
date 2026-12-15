namespace Models.HitBox.Data;

public class HitBoxShapesData
{
	public PhysicsListData<HitBoxSphereShape> Spheres; //Field offset: 0x10
	public PhysicsListData<HitBoxCapsuleShape> Capsules; //Field offset: 0x18
	public PhysicsListData<HitBoxBoxShape> Boxes; //Field offset: 0x20
	public PhysicsListData<HitBoxHullShape> Hulls; //Field offset: 0x28
	public PhysicsLinkedListData<HullShapeData> HullData; //Field offset: 0x30

	public HitBoxShapesData() { }

	public HitBoxShapesData Copy() { }

}

