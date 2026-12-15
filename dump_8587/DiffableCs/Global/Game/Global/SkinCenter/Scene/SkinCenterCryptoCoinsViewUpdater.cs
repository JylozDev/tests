namespace Game.Global.SkinCenter.Scene;

public class SkinCenterCryptoCoinsViewUpdater : IUpdater
{
	private readonly SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> _loadingModel; //Field offset: 0x10
	private readonly Transform _container; //Field offset: 0x18
	private IDisposableContent<Transform> _disposableContent; //Field offset: 0x20

	public SkinCenterCryptoCoinsViewUpdater(SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> loadingModel, Transform container, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

