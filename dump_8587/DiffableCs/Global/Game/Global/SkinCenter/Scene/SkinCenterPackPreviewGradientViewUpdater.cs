namespace Game.Global.SkinCenter.Scene;

public class SkinCenterPackPreviewGradientViewUpdater : IUpdater
{
	private static readonly int _leftColorProperty; //Field offset: 0x0
	private static readonly int _leftAreaProperty; //Field offset: 0x4
	private static readonly int _leftPositionProperty; //Field offset: 0x8
	private static readonly int _rightColorProperty; //Field offset: 0xC
	private static readonly int _rightAreaProperty; //Field offset: 0x10
	private static readonly int _rightPositionProperty; //Field offset: 0x14
	private static readonly int _surface; //Field offset: 0x18
	private static readonly int _blend; //Field offset: 0x1C
	private static readonly int _castShadows; //Field offset: 0x20
	private static readonly int _cull; //Field offset: 0x24
	private static readonly int _dstBlend; //Field offset: 0x28
	private static readonly int _dstBlendAlpha; //Field offset: 0x2C
	private static readonly int _srcBlend; //Field offset: 0x30
	private static readonly int _srcBlendAlpha; //Field offset: 0x34
	private static readonly int _zTest; //Field offset: 0x38
	private static readonly int _zWrite; //Field offset: 0x3C
	private static readonly int _zWriteControl; //Field offset: 0x40
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly BattlePassViewDescriptions _battlePassViewDescriptions; //Field offset: 0x20
	private readonly MeshRenderer[] _geoRenderers; //Field offset: 0x28
	private readonly Material _gradientMaterial; //Field offset: 0x30
	private readonly List<Material> _materialsBuffer; //Field offset: 0x38
	private GradientData _currentGradient; //Field offset: 0x40
	private bool _isGradientApplied; //Field offset: 0x48

	private static SkinCenterPackPreviewGradientViewUpdater() { }

	public SkinCenterPackPreviewGradientViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView skinCenterView, SkinCenterShopPacksViewDescriptions viewDescriptions, BattlePassViewDescriptions battlePassViewDescriptions, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__25_0() { }

	private void AddGradientMaterial() { }

	private GradientData GetGradient() { }

	private void RemoveGradientMaterial() { }

	private void SetGradient(GradientData gradient) { }

	public override void Update() { }

}

