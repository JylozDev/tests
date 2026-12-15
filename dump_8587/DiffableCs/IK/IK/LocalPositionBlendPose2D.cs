namespace IK;

[CreateAssetMenu(fileName = "LocalPositionPoseBone_Blend", menuName = "ScriptableObjects/IK/Target2/LocalPositionPose_Blend")]
public class LocalPositionBlendPose2D : BlendPose2D<Vector3>
{

	public LocalPositionBlendPose2D() { }

	protected virtual Vector3 Multiply(Vector3 data, float multiplier) { }

	protected virtual Vector3 Sum(Vector3 x, Vector3 y) { }

}

