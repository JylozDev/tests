namespace Game.Global.SkinCenter.Scene;

public class SkinCenterCrateViewUpdater : IUpdater
{
	private readonly SkinLoadingModel<Boolean> _loadingModel; //Field offset: 0x10
	private readonly LoadedComponentContent<Transform> _model; //Field offset: 0x18
	private readonly Transform _container; //Field offset: 0x20
	private IDisposableContent<Transform> _disposableContent; //Field offset: 0x28

	public SkinCenterCrateViewUpdater(SkinLoadingModel<Boolean> loadingModel, LoadedComponentContent<Transform> model, Transform container, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

