namespace Models.Physics.Shapes.Data;

public class PhysicsShapesData
{
	public PhysicsShapeLinkedListData<PlayerShapeData> Players; //Field offset: 0x10
	public PhysicsShapeLinkedListData<SphereShapeData> Spheres; //Field offset: 0x18
	public PhysicsShapeLinkedListData<BoxShapeData> Boxes; //Field offset: 0x20
	public PhysicsShapeLinkedListData<RoundedBoxShapeData> RoundedBoxes; //Field offset: 0x28
	public PhysicsLinkedListData<TriangleShapeData> Triangles; //Field offset: 0x30
	public PhysicsShapeLinkedListData<CapsuleShapeData> Capsules; //Field offset: 0x38
	public PhysicsShapeLinkedListData<RuntimeHullShapeData> Hulls; //Field offset: 0x40
	public PhysicsLinkedListData<TerrainShapeData> Terrains; //Field offset: 0x48
	public PhysicsLinkedListData<CompoundShapeData> Compounds; //Field offset: 0x50
	public PhysicsLinkedListData<HullShapeData> HullData; //Field offset: 0x58
	public PhysicsLinkedListData<PhysicsShapeLocalTransformData> LocalTransforms; //Field offset: 0x60
	public PhysicsLinkedListData<PhysicsShapeCompoundItemData> CompoundItems; //Field offset: 0x68

	public PhysicsShapesData() { }

}

