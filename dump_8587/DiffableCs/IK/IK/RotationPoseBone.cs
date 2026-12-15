namespace IK;

[CreateAssetMenu(fileName = "RotationPoseBone", menuName = "ScriptableObjects/IK/RotationPose")]
public class RotationPoseBone : PoseBoneSerialized<RotationPoseData>
{

	public RotationPoseBone() { }

	protected virtual void EnsureQuaternionContinuity(ref RotationPoseData data) { }

}

