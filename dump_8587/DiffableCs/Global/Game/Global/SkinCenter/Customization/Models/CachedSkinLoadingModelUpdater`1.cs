namespace Game.Global.SkinCenter.Customization.Models;

public class CachedSkinLoadingModelUpdater : IUpdater
{
	private readonly SkinLoadingModel<T> _loadingModel; //Field offset: 0x0
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x0
	private readonly HashSet<ILoadedContent> _loadedContents; //Field offset: 0x0
	private readonly Func<T> _getCurrentId; //Field offset: 0x0
	private readonly Func<T, IEnumerable`1<ILoadedContent>> _getContent; //Field offset: 0x0
	private readonly T _emptyId; //Field offset: 0x0
	private readonly EqualityComparer<T> _comparer; //Field offset: 0x0
	private readonly List<LoadedContentScope> _finishedScopes; //Field offset: 0x0
	private LoadedContentScope _pendingScope; //Field offset: 0x0

	public CachedSkinLoadingModelUpdater`1(SkinLoadingModel<T> loadingModel, ScopesLoadingModel scopesLoadingModel, HashSet<ILoadedContent> loadedContents, Func<T> getCurrentId, Func<T, IEnumerable`1<ILoadedContent>> getContent, T emptyId, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	private void FinishLoading() { }

	private void StartLoading(T current) { }

	public override void Update() { }

}

