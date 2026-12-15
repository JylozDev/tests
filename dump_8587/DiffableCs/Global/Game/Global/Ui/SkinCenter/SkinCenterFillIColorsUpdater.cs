namespace Game.Global.UI.SkinCenter;

public class SkinCenterFillIColorsUpdater : IUpdater
{
	private readonly SkinCenterContextsModel _contextsModel; //Field offset: 0x10
	private readonly RectTransform _primaryColorContainer; //Field offset: 0x18
	private readonly RectTransform _secondaryColorContainer; //Field offset: 0x20
	private readonly RectTransform _thirdColorContainer; //Field offset: 0x28
	private readonly IComponentInstantiateContent<SkinCenterColorView> _colorContent; //Field offset: 0x30
	private readonly List<IDisposableContent`1<SkinCenterColorView>> _primaryContents; //Field offset: 0x38
	private readonly List<IDisposableContent`1<SkinCenterColorView>> _secondaryContents; //Field offset: 0x40
	private readonly List<IDisposableContent`1<SkinCenterColorView>> _thirdContents; //Field offset: 0x48

	public SkinCenterFillIColorsUpdater(SkinCenterContextsModel contextsModel, RectTransform primaryColorContainer, RectTransform secondaryColorContainer, RectTransform thirdColorContainer, IComponentInstantiateContent<SkinCenterColorView> colorContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

	private void UpdateByItemContext(SkinCenterColorView view, ISkinCenterColorContext itemContext) { }

	private void UpdateContents(List<ISkinCenterColorContext> colorContexts, List<IDisposableContent`1<SkinCenterColorView>> contents, RectTransform container) { }

}

