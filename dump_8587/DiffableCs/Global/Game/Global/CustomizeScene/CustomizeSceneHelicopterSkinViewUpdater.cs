namespace Game.Global.CustomizeScene;

public class CustomizeSceneHelicopterSkinViewUpdater : IUpdater
{
	private readonly SkinLoadingModel<String> _helicopterLoadingModel; //Field offset: 0x10
	private readonly HelicopterSkinViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly Transform _vehicleContainer; //Field offset: 0x20
	private readonly Func<Boolean> _isVisibleFunc; //Field offset: 0x28
	private IDisposableContent<SkinCenterDecorativeHelicopterView> _vehicleDisposableContent; //Field offset: 0x30

	public CustomizeSceneHelicopterSkinViewUpdater(SkinLoadingModel<String> helicopterLoadingModel, HelicopterSkinViewDescriptions viewDescriptions, Transform vehicleContainer, Func<Boolean> isVisibleFunc, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

