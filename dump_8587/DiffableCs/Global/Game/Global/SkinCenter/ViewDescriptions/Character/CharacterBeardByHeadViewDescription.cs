namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class CharacterBeardByHeadViewDescription : ISerializationCallbackReceiver, IIdentified
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__11 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CharacterBeardByHeadViewDescription <>4__this; //Field offset: 0x28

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
		public <GetContentToLoad>d__11(int <>1__state) { }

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

	[CompilerGenerated]
	[InspectorName("HeadId")]
	[SerializeField]
	private string <Id>k__BackingField; //Field offset: 0x10
	[SerializeField]
	public AssetReferenceT<CharacterMeshLodsContent> _meshesContent; //Field offset: 0x18
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterMeshLodsContent> <MeshesContent>k__BackingField; //Field offset: 0x20

	public private override string Id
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

	public CharacterBeardByHeadViewDescription() { }

	[CompilerGenerated]
	public override string get_Id() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterMeshLodsContent> get_MeshesContent() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__11))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	[CompilerGenerated]
	private void set_MeshesContent(NotInstantiateLoadedContent<CharacterMeshLodsContent> value) { }

}

