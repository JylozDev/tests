namespace Content.ContentWrappers;

public class ShaderVariantCollectionContent : LoadedContent<ShaderVariantCollection>, INotInstantiateContent<ShaderVariantCollection>, ILoadedContent
{

	public ShaderVariantCollectionContent(AssetReference reference, LoadFlags loadFlags = 0) { }

	protected virtual void AfterLoad() { }

	protected virtual void AfterUnload() { }

}

