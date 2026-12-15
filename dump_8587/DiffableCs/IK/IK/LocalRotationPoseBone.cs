namespace IK;

[CreateAssetMenu(fileName = "RotationPoseBone", menuName = "ScriptableObjects/IK/LocalRotationPose")]
public class LocalRotationPoseBone : PoseBoneSerialized<Quaternion>
{

	public LocalRotationPoseBone() { }

	protected virtual void EnsureQuaternionContinuity(ref Quaternion data) { }

}

