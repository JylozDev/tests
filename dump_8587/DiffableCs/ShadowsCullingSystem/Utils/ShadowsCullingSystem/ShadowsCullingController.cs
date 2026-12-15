namespace Utils.ShadowsCullingSystem;

public class ShadowsCullingController : MonoBehaviour
{
	private const float _shadowCullDistanceSq = 62500; //Field offset: 0x0
	private List<MeshRenderer> _meshRenderers; //Field offset: 0x20
	private ShadowsCuller _shadowsCuller; //Field offset: 0x28
	private Camera _camera; //Field offset: 0x30
	private JobHandle _jobHandle; //Field offset: 0x38
	private bool _jobsStarted; //Field offset: 0x48

	public ShadowsCullingController() { }

	private void Dispose() { }

	private void LateUpdate() { }

	public void ManualUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void ReInitialize() { }

	public void SetMeshRenderers(List<MeshRenderer> meshRenderers) { }

}

