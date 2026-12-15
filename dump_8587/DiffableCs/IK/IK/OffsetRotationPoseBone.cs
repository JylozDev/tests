namespace IK;

[CreateAssetMenu(fileName = "OffsetRotationPoseBone", menuName = "ScriptableObjects/IK/OffsetRotationPose")]
public class OffsetRotationPoseBone : PoseBoneSerialized<OffsetRotationData>
{

	public OffsetRotationPoseBone() { }

	protected virtual void EnsureQuaternionContinuity(ref OffsetRotationData data) { }

}

