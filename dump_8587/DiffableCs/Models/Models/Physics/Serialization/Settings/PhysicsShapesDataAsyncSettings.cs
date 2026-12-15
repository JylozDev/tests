namespace Models.Physics.Serialization.Settings;

public struct PhysicsShapesDataAsyncSettings
{
	public PhysicsShapeLinkedListDataAsyncSettings Players; //Field offset: 0x0
	public PhysicsShapeLinkedListDataAsyncSettings Spheres; //Field offset: 0x24
	public PhysicsShapeLinkedListDataAsyncSettings Boxes; //Field offset: 0x48
	public PhysicsShapeLinkedListDataAsyncSettings RoundedBoxes; //Field offset: 0x6C
	public PhysicsLinkedListDataAsyncSettings Triangles; //Field offset: 0x90
	public PhysicsShapeLinkedListDataAsyncSettings Capsules; //Field offset: 0xA8
	public PhysicsShapeLinkedListDataAsyncSettings Hulls; //Field offset: 0xCC
	public PhysicsAsyncItemsLinkedListDataAsyncSettings Terrains; //Field offset: 0xF0
	public PhysicsLinkedListDataAsyncSettings Compounds; //Field offset: 0x100
	public PhysicsLinkedListDataAsyncSettings HullData; //Field offset: 0x118
	public PhysicsLinkedListDataAsyncSettings LocalTransforms; //Field offset: 0x130
	public PhysicsLinkedListDataAsyncSettings CompoundItems; //Field offset: 0x148
	public PhysicsTerrainShapeDataAsyncSettings Terrain; //Field offset: 0x160

}

