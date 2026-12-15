namespace Models.Physics.Serialization.Settings;

public struct PhysicsStaticShapesDataAsyncSettings
{
	public PhysicsLinkedListDataAsyncSettings Boxes; //Field offset: 0x0
	public PhysicsLinkedListDataAsyncSettings Triangles; //Field offset: 0x18
	public PhysicsLinkedListDataAsyncSettings Capsules; //Field offset: 0x30
	public PhysicsLinkedListDataAsyncSettings Hulls; //Field offset: 0x48
	public PhysicsLinkedListDataAsyncSettings HullData; //Field offset: 0x60

}

