namespace Models.Physics.Constraints.Data;

public class PhysicsConstraintsData
{
	public PhysicsLinkedListData<DistanceNormalConstraintData> DistanceNormalConstraints; //Field offset: 0x10
	public PhysicsLinkedListData<LinearVelocityLimitationConstraintData> LinearVelocityLimitationConstraints; //Field offset: 0x18
	public PhysicsLinkedListData<StaticContactConstraintData> StaticContactConstraints; //Field offset: 0x20

	public PhysicsConstraintsData() { }

}

