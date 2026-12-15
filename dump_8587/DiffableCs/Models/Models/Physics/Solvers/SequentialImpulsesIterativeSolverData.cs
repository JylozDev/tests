namespace Models.Physics.Solvers;

public struct SequentialImpulsesIterativeSolverData
{
	public float AllowedPenetration; //Field offset: 0x0
	public float MinRestitutionVelocity; //Field offset: 0x4
	public float StopConditionCorrectiveImpulse; //Field offset: 0x8
	public int BodiesCount; //Field offset: 0xC
	public int ContactsRawCount; //Field offset: 0x10
	public int StaticContactsRawCount; //Field offset: 0x14
	public int FrictionStaticContactsRawCount; //Field offset: 0x18
	public int DynamicContactsRawCount; //Field offset: 0x1C
	public int DistanceNormalConstraintRawCount; //Field offset: 0x20
	public int LinearVelocityLimitationConstraintRawCount; //Field offset: 0x24
	public int ContactsCount; //Field offset: 0x28
	public int StaticContactsCount; //Field offset: 0x2C
	public int FrictionStaticContactsCount; //Field offset: 0x30
	public int DynamicContactsCount; //Field offset: 0x34
	public int JointsCount; //Field offset: 0x38
	[ReadOnly]
	public NativeArray<SequentialImpulsesIterativeSolverIslandData> Islands; //Field offset: 0x40
	[ReadOnly]
	public NativeArray<PhysicsBodyId> BodiesExternalIds; //Field offset: 0x50
	[ReadOnly]
	public NativeArray<float3> BodiesPosition; //Field offset: 0x60
	[ReadOnly]
	public NativeArray<quaternion> BodiesOrientation; //Field offset: 0x70
	[ReadOnly]
	public NativeArray<float3> BodiesVelocities; //Field offset: 0x80
	[ReadOnly]
	public NativeArray<Single> BodiesInvMass; //Field offset: 0x90
	[ReadOnly]
	public NativeArray<float3> BodiesLocalInvI; //Field offset: 0xA0
	public NativeArray<float3> BodiesInvMassMatrix; //Field offset: 0xB0
	public NativeArray<float3> BodiesVelocityCorrectionVelocities; //Field offset: 0xC0
	public NativeArray<float3> BodiesPositionCorrectionVelocities; //Field offset: 0xD0
	public NativeArray<Int32> ContactsMap; //Field offset: 0xE0
	public NativeArray<float3> ContactsJacobian; //Field offset: 0xF0
	public NativeArray<float3> ContactsImpulseMultiplier; //Field offset: 0x100
	public NativeArray<SequentialImpulsesContactSettings> ContactsSettings; //Field offset: 0x110
	public NativeArray<Int32> StaticContactsMap; //Field offset: 0x120
	public NativeArray<float3> StaticContactsJacobian; //Field offset: 0x130
	public NativeArray<float3> StaticContactsImpulseMultiplier; //Field offset: 0x140
	public NativeArray<SequentialImpulsesContactSettings> StaticContactsSettings; //Field offset: 0x150
	public NativeArray<Int32> FrictionStaticContactsMap; //Field offset: 0x160
	public NativeArray<float3> FrictionStaticContactsJacobian; //Field offset: 0x170
	public NativeArray<float3> FrictionStaticContactsImpulseMultiplier; //Field offset: 0x180
	public NativeArray<SequentialImpulsesFrictionSettings> FrictionStaticContactsSettings; //Field offset: 0x190
	public NativeArray<Int32> DynamicContactsMap; //Field offset: 0x1A0
	public NativeArray<float3> DynamicContactsJacobian; //Field offset: 0x1B0
	public NativeArray<float3> DynamicContactsImpulseMultiplier; //Field offset: 0x1C0
	public NativeArray<SequentialImpulsesContactSettings> DynamicContactsSettings; //Field offset: 0x1D0
	public NativeArray<Int32> JointsMap; //Field offset: 0x1E0
	public NativeArray<float3> JointsJacobian; //Field offset: 0x1F0
	public NativeArray<float3> JointsImpulseMultiplier; //Field offset: 0x200
	public NativeArray<SequentialImpulsesJointSettings> JointsSettings; //Field offset: 0x210
	[ReadOnly]
	public NativeArray<SequentialImpulsesIterativeSolverContactRawData> ContactsRawData; //Field offset: 0x220
	[ReadOnly]
	public NativeArray<SequentialImpulsesIterativeSolverStaticContactRawData> StaticContactsRawData; //Field offset: 0x230
	[ReadOnly]
	public NativeArray<SequentialImpulsesIterativeSolverFrictionStaticContactRawData> FrictionStaticContactsRawData; //Field offset: 0x240
	[ReadOnly]
	public NativeArray<SequentialImpulsesIterativeSolverDynamicContactRawData> DynamicContactsRawData; //Field offset: 0x250
	[ReadOnly]
	public NativeArray<SequentialImpulsesIterativeSolverDistanceNormalConstraintRawData> DistanceNormalConstraintRawData; //Field offset: 0x260
	[ReadOnly]
	public NativeArray<SequentialImpulsesIterativeSolverLinearVelocityLimitationConstraintRawData> LinearVelocityLimitationConstraintRawData; //Field offset: 0x270
	public NativeArray<Single> ContactsVelocityCorrectionAccumulatedImpulses; //Field offset: 0x280
	public NativeArray<Single> ContactsPositionCorrectionAccumulatedImpulses; //Field offset: 0x290
	public NativeArray<Single> StaticContactsVelocityCorrectionAccumulatedImpulses; //Field offset: 0x2A0
	public NativeArray<Single> StaticContactsPositionCorrectionAccumulatedImpulses; //Field offset: 0x2B0
	public NativeArray<Single> FrictionStaticContactsVelocityCorrectionAccumulatedImpulses; //Field offset: 0x2C0
	public NativeArray<Single> DynamicContactsVelocityCorrectionAccumulatedImpulses; //Field offset: 0x2D0
	public NativeArray<Single> DynamicContactsPositionCorrectionAccumulatedImpulses; //Field offset: 0x2E0
	public NativeArray<Single> JointsVelocityCorrectionAccumulatedImpulses; //Field offset: 0x2F0

}

