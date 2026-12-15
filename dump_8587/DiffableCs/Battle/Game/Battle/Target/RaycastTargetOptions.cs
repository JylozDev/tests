namespace Game.Battle.Target;

public struct RaycastTargetOptions : IEquatable<RaycastTargetOptions>, ISerializationCallbackReceiver
{
	[SerializeField]
	public Vector3 FaceDirection; //Field offset: 0x0
	[Range(0, 180)]
	[SerializeField]
	public float FaceInteractionAngle; //Field offset: 0xC
	public float InteractionAngleCos; //Field offset: 0x10

	public virtual bool Equals(object obj) { }

	public override bool Equals(RaycastTargetOptions other) { }

	public virtual int GetHashCode() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public static bool op_Equality(RaycastTargetOptions rto1, RaycastTargetOptions rto2) { }

	public static bool op_Inequality(RaycastTargetOptions rto1, RaycastTargetOptions rto2) { }

}

