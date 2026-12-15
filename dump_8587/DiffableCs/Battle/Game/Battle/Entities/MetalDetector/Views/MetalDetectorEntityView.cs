namespace Game.Battle.Entities.MetalDetector.Views;

public class MetalDetectorEntityView : MonoBehaviour
{
	[SerializeField]
	private SoundEventView _soundEventView; //Field offset: 0x20
	[SerializeField]
	private MeshRenderer[] _bulbsMeshRenderers; //Field offset: 0x28
	[SerializeField]
	private Material _successMaterial; //Field offset: 0x30
	[SerializeField]
	private Material _failMaterial; //Field offset: 0x38

	public MetalDetectorEntityView() { }

	public void StartSignaling() { }

	public void StopSignaling() { }

}

