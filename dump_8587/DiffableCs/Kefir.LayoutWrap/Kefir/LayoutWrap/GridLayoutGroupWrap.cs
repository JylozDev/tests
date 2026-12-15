namespace Kefir.LayoutWrap;

public class GridLayoutGroupWrap : GridLayoutGroup, IResetWrap
{
	[SerializeField]
	private bool _useInPlayMode; //Field offset: 0x80
	private bool _disableOnNextUpdate; //Field offset: 0x81

	public GridLayoutGroupWrap() { }

	private void LateUpdate() { }

	public override void Reset() { }

	private void Update() { }

}

