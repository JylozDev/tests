namespace Game.Battle.Entities.Helicopter.Views;

public class HelicopterBladeBlurView : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer[] _bladeMeshRenderers; //Field offset: 0x20
	[SerializeField]
	private MeshRenderer[] _blurMeshRenderers; //Field offset: 0x28
	private MaterialPropertyBlock _propertyBlock; //Field offset: 0x30

	public HelicopterBladeBlurView() { }

	private void Awake() { }

	public void SetActiveBladeMeshRenderers(bool isActive) { }

	public void SetActiveBlurMeshRenderers(bool isActive) { }

	public void UpdateBladeMeshRenderers(float normalizedRotationSpeed) { }

	public void UpdateBlurMeshRenderers(float normalizedRotationSpeed) { }

}

