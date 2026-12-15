namespace IK;

[CreateAssetMenu(fileName = "LocalRotationPoseBone_Blend", menuName = "ScriptableObjects/IK/Target2/LocalRotationPose_Blend")]
public class LocalRotationBlendPose2D : BlendPose2D<Quaternion>
{

	public LocalRotationBlendPose2D() { }

	protected virtual Quaternion Multiply(Quaternion data, float multiplier) { }

	protected virtual Quaternion Sum(Quaternion x, Quaternion y) { }

}

