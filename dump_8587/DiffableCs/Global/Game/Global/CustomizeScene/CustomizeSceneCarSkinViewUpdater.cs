namespace Game.Global.CustomizeScene;

public class CustomizeSceneCarSkinViewUpdater : IUpdater
{
	private readonly SkinLoadingModel<String> _carLoadingModel; //Field offset: 0x10
	private readonly CarSkinViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly Transform _vehicleContainer; //Field offset: 0x20
	private readonly Func<Boolean> _isVisibleFunc; //Field offset: 0x28
	private IDisposableContent<SkinCenterDecorativeCarView> _vehicleDisposableContent; //Field offset: 0x30

	public CustomizeSceneCarSkinViewUpdater(SkinLoadingModel<String> carLoadingModel, CarSkinViewDescriptions viewDescriptions, Transform vehicleContainer, Func<Boolean> isVisibleFunc, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private void Init() { }

	public override void Update() { }

}

