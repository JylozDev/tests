namespace Kefir.LayoutWrap;

public class AspectRatioFitterWrap : AspectRatioFitter, IResetWrap
{
	[SerializeField]
	private bool _useInPlayMode; //Field offset: 0x38
	private bool _disableOnNextUpdate; //Field offset: 0x39

	public AspectRatioFitterWrap() { }

	private void LateUpdate() { }

	public override void Reset() { }

	protected virtual void Update() { }

}

