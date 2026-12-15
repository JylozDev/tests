namespace Models.Physics.Serialization.Settings;

public struct PhysicsDataSerializationAsyncSettings
{
	public PhysicsStaticShapesDataAsyncSettings StaticShapes; //Field offset: 0x0
	public PhysicsLinkedListDataAsyncSettings StaticBodies; //Field offset: 0x78
	public PhysicsShapesDataAsyncSettings Shapes; //Field offset: 0x90
	public PhysicsLinkedListDataAsyncSettings RigidBodies; //Field offset: 0x208
	public PhysicsLinkedListDataAsyncSettings ConstraintPointers; //Field offset: 0x220
	public PhysicsConstraintsDataAsyncSettings Constraints; //Field offset: 0x238
	public ArrayAsyncSerializerSettings BVHTree; //Field offset: 0x280
	public PhysicsRegularGridDataAsyncSettings RegularGrid; //Field offset: 0x28C
	public PhysicsLinkedListDataAsyncSettings BodyIdLinkedList; //Field offset: 0x2C8

}

