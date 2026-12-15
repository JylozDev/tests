namespace Kefir.LayoutWrap;

public class VerticalLayoutGroupWrap : VerticalLayoutGroup, IResetWrap
{
	[SerializeField]
	private bool _useInPlayMode; //Field offset: 0x70
	private bool _disableOnNextUpdate; //Field offset: 0x71

	public VerticalLayoutGroupWrap() { }

	private void LateUpdate() { }

	public override void Reset() { }

	private void Update() { }

}

