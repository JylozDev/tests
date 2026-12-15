namespace Utils.Grass.Scripts;

public class GrassConfig : ILoadedContentScope, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private List<AssetReferenceT`1<PrototypeViewDescription>> <PrototypesRef>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private AssetReferenceT<GrassData> <GrassDataRef>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private NotInstantiateLoadedContent<GrassData> <GrassDataContent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private NotInstantiateLoadedContent<PrototypeViewDescription>[] <PrototypesContent>k__BackingField; //Field offset: 0x30

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NotInstantiateLoadedContent<GrassData> GrassDataContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AssetReferenceT<GrassData> GrassDataRef
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public NotInstantiateLoadedContent<PrototypeViewDescription>[] PrototypesContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private List<AssetReferenceT`1<PrototypeViewDescription>> PrototypesRef
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GrassConfig() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<GrassData> get_GrassDataContent() { }

	[CompilerGenerated]
	public AssetReferenceT<GrassData> get_GrassDataRef() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<PrototypeViewDescription>[] get_PrototypesContent() { }

	[CompilerGenerated]
	public List<AssetReferenceT`1<PrototypeViewDescription>> get_PrototypesRef() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	public void set_GrassDataContent(NotInstantiateLoadedContent<GrassData> value) { }

	[CompilerGenerated]
	public void set_GrassDataRef(AssetReferenceT<GrassData> value) { }

	[CompilerGenerated]
	public void set_PrototypesContent(NotInstantiateLoadedContent<PrototypeViewDescription>[] value) { }

	[CompilerGenerated]
	private void set_PrototypesRef(List<AssetReferenceT`1<PrototypeViewDescription>> value) { }

}

