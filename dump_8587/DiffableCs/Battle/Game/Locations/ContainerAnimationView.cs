namespace Game.Locations;

public class ContainerAnimationView : MonoBehaviour
{
	[SerializeField]
	private TweenGroup _tween; //Field offset: 0x20
	private bool _hasAnimation; //Field offset: 0x28

	public ContainerAnimationView() { }

	private void OnEnable() { }

	public void OpenInstantly() { }

	public void PlayOpen() { }

	public void Reset() { }

}

