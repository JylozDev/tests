namespace UnityEngine.LowLevelPhysics2D;

[NativeHeader("Modules/Physics2D/LowLevel/PhysicsWorldManager2D.h")]
[NativeHeader("Modules/Physics2D/LowLevel/PhysicsLowLevel2D.h")]
[StaticAccessor("PhysicsLowLevel2D", StaticAccessorType::DoubleColon (2))]
internal static class PhysicsLowLevelScripting2D
{
	public struct PhysicsBuffer : IDisposable
	{
		private IntPtr m_Buffer; //Field offset: 0x0
		private int m_Size; //Field offset: 0x8
		private Allocator m_Allocator; //Field offset: 0xC

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 8
		}

		public override void Dispose() { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		[IsReadOnly]
		public NativeArray<T> ToNativeArray() { }

		[IsReadOnly]
		public ReadOnlySpan<T> ToReadOnlySpan() { }

		[IsReadOnly]
		public Span<T> ToSpan() { }

		[IsReadOnly]
		public virtual string ToString() { }

	}


	[NativeMethod(Name = "PhysicsDistanceJoint::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsDistanceJointDefinition DistanceJoint_GetDefaultDefinition(bool useSettings) { }

	private static void DistanceJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsDistanceJointDefinition ret) { }

	[NativeMethod(Name = "PhysicsFixedJoint::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsFixedJointDefinition FixedJoint_GetDefaultDefinition(bool useSettings) { }

	private static void FixedJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsFixedJointDefinition ret) { }

	[NativeMethod(Name = "PhysicsHingeJoint::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsHingeJointDefinition HingeJoint_GetDefaultDefinition(bool useSettings) { }

	private static void HingeJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsHingeJointDefinition ret) { }

	[NativeMethod(Name = "PhysicsAABB::IsValid", IsThreadSafe = True)]
	internal static bool PhysicsAABB_IsValid(PhysicsAABB aabb) { }

	private static bool PhysicsAABB_IsValid_Injected(in PhysicsAABB aabb) { }

	[NativeMethod(Name = "PhysicsBody::GetBodyType", IsThreadSafe = True)]
	internal static BodyType PhysicsBody_GetBodyType(PhysicsBody body) { }

	private static BodyType PhysicsBody_GetBodyType_Injected(in PhysicsBody body) { }

	[NativeMethod(Name = "PhysicsBody::GetCallbackTarget", IsThreadSafe = True)]
	internal static object PhysicsBody_GetCallbackTarget(PhysicsBody body) { }

	private static object PhysicsBody_GetCallbackTarget_Injected(in PhysicsBody body) { }

	[NativeMethod(Name = "PhysicsBody::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsBodyDefinition PhysicsBody_GetDefaultDefinition(bool useSettings) { }

	private static void PhysicsBody_GetDefaultDefinition_Injected(bool useSettings, out PhysicsBodyDefinition ret) { }

	[NativeMethod(Name = "PhysicsBody::IsValid", IsThreadSafe = True)]
	internal static bool PhysicsBody_IsValid(PhysicsBody body) { }

	private static bool PhysicsBody_IsValid_Injected(in PhysicsBody body) { }

	[NativeMethod(Name = "PhysicsChain::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsChainDefinition PhysicsChain_GetDefaultDefinition(bool useSettings) { }

	private static void PhysicsChain_GetDefaultDefinition_Injected(bool useSettings, out PhysicsChainDefinition ret) { }

	[NativeMethod(Name = "PhysicsLowLevel2D::PhysicsContactId::IsValid", IsThreadSafe = True)]
	internal static bool PhysicsContactId_IsValid(ContactId contactId) { }

	private static bool PhysicsContactId_IsValid_Injected(in ContactId contactId) { }

	[NativeMethod(Name = "PhysicsLowLevel2D::GetBypassLowLevel")]
	[StaticAccessor("GetPhysicsLowLevel2D()", StaticAccessorType::Arrow (1))]
	internal static bool PhysicsGlobal_GetBypassLowLevel() { }

	[NativeMethod(Name = "PhysicsLowLevel2D::IsRenderingAllowed")]
	[StaticAccessor("GetPhysicsLowLevel2D()", StaticAccessorType::Arrow (1))]
	internal static bool PhysicsGlobal_IsRenderingAllowed() { }

	[NativeMethod(Name = "PhysicsWorldManager2D::PopulateWorldTransformWrite")]
	[StaticAccessor("GetPhysicsLowLevel2D()->GetWorldManager2D()", StaticAccessorType::Arrow (1))]
	internal static int PhysicsGlobal_PopulateWorldTransformWrite(PhysicsWorld world, IntPtr transformAccessArrayIntPtr, Span<TransformWriteTween> transformWriteTweensArray) { }

	private static int PhysicsGlobal_PopulateWorldTransformWrite_Injected(in PhysicsWorld world, IntPtr transformAccessArrayIntPtr, ref ManagedSpanWrapper transformWriteTweensArray) { }

	[NativeMethod(Name = "PhysicsJoint::GetCallbackTarget", IsThreadSafe = True)]
	internal static object PhysicsJoint_GetCallbackTarget(PhysicsJoint joint) { }

	private static object PhysicsJoint_GetCallbackTarget_Injected(in PhysicsJoint joint) { }

	[NativeMethod(Name = "PhysicsJoint::GetJointType", IsThreadSafe = True)]
	internal static JointType PhysicsJoint_GetJointType(PhysicsJoint joint) { }

	private static JointType PhysicsJoint_GetJointType_Injected(in PhysicsJoint joint) { }

	[NativeMethod(Name = "PhysicsJoint::IsValid", IsThreadSafe = True)]
	internal static bool PhysicsJoint_IsValid(PhysicsJoint joint) { }

	private static bool PhysicsJoint_IsValid_Injected(in PhysicsJoint joint) { }

	[NativeMethod(Name = "PhysicsMath::Atan2", IsThreadSafe = True)]
	internal static float PhysicsMath_Atan2(float y, float x) { }

	[NativeMethod(Name = "PhysicsRotate::Create", IsThreadSafe = True)]
	internal static PhysicsRotate PhysicsRotate_CreateAngle(float angle) { }

	private static void PhysicsRotate_CreateAngle_Injected(float angle, out PhysicsRotate ret) { }

	[NativeMethod(Name = "PhysicsRotate::GetAngle", IsThreadSafe = True)]
	internal static float PhysicsRotate_GetAngle(PhysicsRotate rotate) { }

	private static float PhysicsRotate_GetAngle_Injected(in PhysicsRotate rotate) { }

	[NativeMethod(Name = "PhysicsRotate::IsValid", IsThreadSafe = True)]
	internal static bool PhysicsRotate_IsValid(PhysicsRotate rotation) { }

	private static bool PhysicsRotate_IsValid_Injected(in PhysicsRotate rotation) { }

	[NativeMethod(Name = "PhysicsShape::GetCallbackTarget", IsThreadSafe = True)]
	internal static object PhysicsShape_GetCallbackTarget(PhysicsShape shape) { }

	private static object PhysicsShape_GetCallbackTarget_Injected(in PhysicsShape shape) { }

	[NativeMethod(Name = "PhysicsShape::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsShapeDefinition PhysicsShape_GetDefaultDefinition(bool useSettings) { }

	private static void PhysicsShape_GetDefaultDefinition_Injected(bool useSettings, out PhysicsShapeDefinition ret) { }

	[NativeMethod(Name = "PhysicsShape::GetDefaultSurfaceMaterial", IsThreadSafe = True)]
	internal static SurfaceMaterial PhysicsShape_GetDefaultSurfaceMaterial() { }

	private static void PhysicsShape_GetDefaultSurfaceMaterial_Injected(out SurfaceMaterial ret) { }

	[NativeMethod(Name = "PhysicsShape::GetShapeType", IsThreadSafe = True)]
	internal static ShapeType PhysicsShape_GetShapeType(PhysicsShape shape) { }

	private static ShapeType PhysicsShape_GetShapeType_Injected(in PhysicsShape shape) { }

	[NativeMethod(Name = "PhysicsShape::IsValid", IsThreadSafe = True)]
	internal static bool PhysicsShape_IsValid(PhysicsShape shape) { }

	private static bool PhysicsShape_IsValid_Injected(in PhysicsShape shape) { }

	[NativeMethod(Name = "PhysicsWorld::DrawAllWorlds")]
	internal static void PhysicsWorld_DrawAllWorlds(PhysicsAABB drawAABB) { }

	private static void PhysicsWorld_DrawAllWorlds_Injected(in PhysicsAABB drawAABB) { }

	[NativeMethod(Name = "PhysicsWorld::GetBodyUpdateCallbackTargets", IsThreadSafe = True)]
	internal static BodyUpdateCallbackTargets PhysicsWorld_GetBodyUpdateCallbackTargets(PhysicsWorld world, Allocator allocator) { }

	private static void PhysicsWorld_GetBodyUpdateCallbackTargets_Injected(in PhysicsWorld world, Allocator allocator, out BodyUpdateCallbackTargets ret) { }

	[NativeMethod(Name = "PhysicsWorld::GetContactCallbackTargets", IsThreadSafe = True)]
	internal static ContactCallbackTargets PhysicsWorld_GetContactCallbackTargets(PhysicsWorld world, Allocator allocator) { }

	private static void PhysicsWorld_GetContactCallbackTargets_Injected(in PhysicsWorld world, Allocator allocator, out ContactCallbackTargets ret) { }

	[NativeMethod(Name = "PhysicsWorld::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsWorldDefinition PhysicsWorld_GetDefaultDefinition(bool useSettings) { }

	private static void PhysicsWorld_GetDefaultDefinition_Injected(bool useSettings, out PhysicsWorldDefinition ret) { }

	[NativeMethod(Name = "PhysicsWorld::GetJointThresholdCallbackTargets", IsThreadSafe = True)]
	internal static JointThresholdCallbackTargets PhysicsWorld_GetJointThresholdCallbackTargets(PhysicsWorld world, Allocator allocator) { }

	private static void PhysicsWorld_GetJointThresholdCallbackTargets_Injected(in PhysicsWorld world, Allocator allocator, out JointThresholdCallbackTargets ret) { }

	[NativeMethod(Name = "PhysicsWorld::GetRenderMaterial", IsThreadSafe = True)]
	internal static Material PhysicsWorld_GetRenderMaterial(string editorResourceName, string playerResourceName) { }

	private static IntPtr PhysicsWorld_GetRenderMaterial_Injected(ref ManagedSpanWrapper editorResourceName, ref ManagedSpanWrapper playerResourceName) { }

	[NativeMethod(Name = "PhysicsWorld::GetTriggerCallbackTargets", IsThreadSafe = True)]
	internal static TriggerCallbackTargets PhysicsWorld_GetTriggerCallbackTargets(PhysicsWorld world, Allocator allocator) { }

	private static void PhysicsWorld_GetTriggerCallbackTargets_Injected(in PhysicsWorld world, Allocator allocator, out TriggerCallbackTargets ret) { }

	[NativeMethod(Name = "PhysicsWorld::IsValid", IsThreadSafe = True)]
	internal static bool PhysicsWorld_IsValid(PhysicsWorld world) { }

	private static bool PhysicsWorld_IsValid_Injected(in PhysicsWorld world) { }

	[NativeMethod(Name = "PhysicsWorld::SetTransformWriteTweens", IsThreadSafe = True)]
	internal static void PhysicsWorld_SetTransformWriteTweens(PhysicsWorld world, ReadOnlySpan<TransformWriteTween> transformWriteTweens) { }

	private static void PhysicsWorld_SetTransformWriteTweens_Injected(in PhysicsWorld world, ref ManagedSpanWrapper transformWriteTweens) { }

	[NativeMethod(Name = "PhysicsRelativeJoint::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsRelativeJointDefinition RelativeJoint_GetDefaultDefinition(bool useSettings) { }

	private static void RelativeJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsRelativeJointDefinition ret) { }

	[NativeMethod(Name = "PhysicsSliderJoint::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsSliderJointDefinition SliderJoint_GetDefaultDefinition(bool useSettings) { }

	private static void SliderJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsSliderJointDefinition ret) { }

	[NativeMethod(Name = "PhysicsWheelJoint::GetDefaultDefinition", IsThreadSafe = True)]
	internal static PhysicsWheelJointDefinition WheelJoint_GetDefaultDefinition(bool useSettings) { }

	private static void WheelJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsWheelJointDefinition ret) { }

}

