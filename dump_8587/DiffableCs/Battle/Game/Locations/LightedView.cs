namespace Game.Locations;

public class LightedView : MonoBehaviour
{
	[SerializeField]
	private Renderer[] _rendererList; //Field offset: 0x20
	private bool _instantiated; //Field offset: 0x28
	private Nullable<Boolean> _value; //Field offset: 0x29

	public LightedView() { }

	private void OnDestroy() { }

	public void SetLight(bool isLight) { }

}

