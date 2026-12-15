namespace Utils.ShinySSRR.Runtime.Extension;

public class CarReflectionRenderersController : MonoBehaviour
{
	[SerializeField]
	private Transform[] _originals; //Field offset: 0x20
	[SerializeField]
	private Transform[] _reflections; //Field offset: 0x28

	public CarReflectionRenderersController() { }

	public void LateUpdate() { }

}

