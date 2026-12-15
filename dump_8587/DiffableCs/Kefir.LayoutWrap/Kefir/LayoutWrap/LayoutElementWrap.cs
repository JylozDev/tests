namespace Kefir.LayoutWrap;

public class LayoutElementWrap : LayoutElement, IResetWrap
{
	[SerializeField]
	private bool _useInPlayMode; //Field offset: 0x40
	private bool _disableOnNextUpdate; //Field offset: 0x41

	public LayoutElementWrap() { }

	private void LateUpdate() { }

	public override void Reset() { }

	private void Update() { }

}

