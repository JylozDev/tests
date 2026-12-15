namespace Game.Battle.Afak;

public class AfakSuppliesView : MonoBehaviour
{
	[SerializeField]
	private Transform _parentTransform; //Field offset: 0x20
	[SerializeField]
	private MeshFilter _meshFilter; //Field offset: 0x28
	[SerializeField]
	private MeshRenderer _renderer; //Field offset: 0x30
	[SerializeField]
	[Space]
	private Mesh _syringeMesh; //Field offset: 0x38
	[SerializeField]
	private Mesh _staplerMesh; //Field offset: 0x40
	[SerializeField]
	private Mesh _bandageMesh; //Field offset: 0x48

	public AfakSuppliesView() { }

	public void ActivateBandage(Vector3 localPosition, Quaternion localRotation) { }

	public void ActivateStapler(Vector3 localPosition, Quaternion localRotation) { }

	public void ActivateSyringe(Vector3 localPosition, Quaternion localRotation) { }

	public void Disable() { }

}

