namespace Models.Physics.Serialization.Settings;

public struct PhysicsConstraintsDataAsyncSettings
{
	public PhysicsLinkedListDataAsyncSettings DistanceNormalConstraints; //Field offset: 0x0
	public PhysicsLinkedListDataAsyncSettings LinearVelocityLimitationConstraints; //Field offset: 0x18
	public PhysicsLinkedListDataAsyncSettings StaticContactConstraints; //Field offset: 0x30

}

