namespace Game.Global.SkinCenter.Scene;

public class SkinCenterSceneGroundView : MonoBehaviour
{
	private static int _TransparencyHorizonLevel; //Field offset: 0x0
	[SerializeField]
	private MeshRenderer _meshRenderer; //Field offset: 0x20

	private static SkinCenterSceneGroundView() { }

	public SkinCenterSceneGroundView() { }

	private void OnDestroy() { }

	public void SetReflectionData(float transparencyHorizonLevel) { }

}

