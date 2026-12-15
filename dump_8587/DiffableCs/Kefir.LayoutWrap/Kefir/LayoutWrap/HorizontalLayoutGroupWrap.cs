namespace Kefir.LayoutWrap;

public class HorizontalLayoutGroupWrap : HorizontalLayoutGroup, IResetWrap
{
	[SerializeField]
	private bool _useInPlayMode; //Field offset: 0x70
	private bool _disableOnNextUpdate; //Field offset: 0x71

	public HorizontalLayoutGroupWrap() { }

	protected void LateUpdate() { }

	public override void Reset() { }

	private void Update() { }

}

