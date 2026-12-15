namespace Kefir.LayoutWrap;

[DefaultExecutionOrder(-1000)]
public class ResetWrappers : MonoBehaviour
{
	private readonly List<IResetWrap> _wraps; //Field offset: 0x20

	public ResetWrappers() { }

	private void Awake() { }

	private void OnEnable() { }

	public void Reset() { }

}

