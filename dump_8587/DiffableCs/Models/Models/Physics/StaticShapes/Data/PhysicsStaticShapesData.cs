namespace Models.Physics.StaticShapes.Data;

public class PhysicsStaticShapesData
{
	public PhysicsLinkedListData<StaticBoxShapeData> Boxes; //Field offset: 0x10
	public PhysicsLinkedListData<StaticTriangleShapeData> Triangles; //Field offset: 0x18
	public PhysicsLinkedListData<StaticCapsuleShapeData> Capsules; //Field offset: 0x20
	public PhysicsLinkedListData<StaticHullShapeData> Hulls; //Field offset: 0x28
	public PhysicsLinkedListData<HullShapeData> HullData; //Field offset: 0x30

	public PhysicsStaticShapesData() { }

}

