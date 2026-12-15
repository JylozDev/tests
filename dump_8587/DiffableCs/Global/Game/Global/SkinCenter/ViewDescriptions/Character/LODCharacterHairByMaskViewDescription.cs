namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class LODCharacterHairByMaskViewDescription : ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__17 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public LODCharacterHairByMaskViewDescription <>4__this; //Field offset: 0x28

		private override ILoadedContent System.Collections.Generic.IEnumerator<Content.ContentWrappers.ILoadedContent>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetContentToLoad>d__17(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ILoadedContent> System.Collections.Generic.IEnumerable<Content.ContentWrappers.ILoadedContent>.GetEnumerator() { }

		[DebuggerHidden]
		private override ILoadedContent System.Collections.Generic.IEnumerator<Content.ContentWrappers.ILoadedContent>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private MaskType <MaskType>k__BackingField; //Field offset: 0x18
	[SerializeField]
	public AssetReferenceT<CharacterHairMaterialsContent> _materialsContent; //Field offset: 0x20
	[SerializeField]
	public AssetReferenceT<CharacterMeshLodsContent> _meshesContent; //Field offset: 0x28
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterHairMaterialsContent> <MaterialsContent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterMeshLodsContent> <MeshesContent>k__BackingField; //Field offset: 0x38

	public private MaskType MaskType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private NotInstantiateLoadedContent<CharacterHairMaterialsContent> MaterialsContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotInstantiateLoadedContent<CharacterMeshLodsContent> MeshesContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LODCharacterHairByMaskViewDescription() { }

	[CompilerGenerated]
	public MaskType get_MaskType() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterHairMaterialsContent> get_MaterialsContent() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterMeshLodsContent> get_MeshesContent() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__17))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_MaskType(MaskType value) { }

	[CompilerGenerated]
	private void set_MaterialsContent(NotInstantiateLoadedContent<CharacterHairMaterialsContent> value) { }

	[CompilerGenerated]
	private void set_MeshesContent(NotInstantiateLoadedContent<CharacterMeshLodsContent> value) { }

}

