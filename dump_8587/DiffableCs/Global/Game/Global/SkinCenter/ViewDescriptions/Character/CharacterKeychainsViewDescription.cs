namespace Game.Global.SkinCenter.ViewDescriptions.Character;

[CreateAssetMenu(fileName = "CharacterKeychainsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/KeychainsViewDescription")]
public class CharacterKeychainsViewDescription : SkinCenterCellViewDescriptions<CharacterKeychainDescription, CharacterKeychainViewDescription>
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__9 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CharacterKeychainsViewDescription <>4__this; //Field offset: 0x28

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
		public <GetContentToLoad>d__9(int <>1__state) { }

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

	[SerializeField]
	public AssetReferenceT<CharacterKeychainMeshesContent> _meshesContent; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterEmptyCellViewDescription <EmptyCell>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterKeychainMeshesContent> <Content>k__BackingField; //Field offset: 0x38

	public private NotInstantiateLoadedContent<CharacterKeychainMeshesContent> Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterEmptyCellViewDescription EmptyCell
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterKeychainsViewDescription() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterKeychainMeshesContent> get_Content() { }

	[CompilerGenerated]
	public SkinCenterEmptyCellViewDescription get_EmptyCell() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__9))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	[CompilerGenerated]
	private void set_Content(NotInstantiateLoadedContent<CharacterKeychainMeshesContent> value) { }

	[CompilerGenerated]
	private void set_EmptyCell(SkinCenterEmptyCellViewDescription value) { }

}

