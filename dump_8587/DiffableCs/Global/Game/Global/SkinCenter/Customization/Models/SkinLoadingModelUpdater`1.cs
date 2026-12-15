namespace Game.Global.SkinCenter.Customization.Models;

public class SkinLoadingModelUpdater : IUpdater
{
	private readonly SkinLoadingModel<T> _loadingModel; //Field offset: 0x0
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x0
	private readonly Func<T> _getCurrentId; //Field offset: 0x0
	private readonly Func<T, ILoadedContentScope> _getScope; //Field offset: 0x0
	private readonly T _emptyId; //Field offset: 0x0
	private readonly EqualityComparer<T> _comparer; //Field offset: 0x0
	private ILoadedContentScope _lastScope; //Field offset: 0x0
	private T _lastId; //Field offset: 0x0

	public SkinLoadingModelUpdater`1(SkinLoadingModel<T> loadingModel, ScopesLoadingModel scopesLoadingModel, Func<T> getCurrentId, Func<T, ILoadedContentScope> getScope, T emptyId, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

}

