namespace Game.Global;

public class ScopesLoadingModel
{
	public bool IsLoading; //Field offset: 0x10
	public readonly HashSet<ILoadedContentScope> LoadedScopes; //Field offset: 0x18
	public readonly List<ILoadedContentScope> ScopesToLoad; //Field offset: 0x20
	public readonly List<ILoadedContentScope> ScopesToUnload; //Field offset: 0x28

	public ScopesLoadingModel() { }

	public void Load(ILoadedContentScope scope) { }

	public void UnLoad(ILoadedContentScope scope) { }

}

