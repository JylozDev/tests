namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class CharacterFMarkViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__32 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CharacterFMarkViewDescription <>4__this; //Field offset: 0x28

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
		public <GetContentToLoad>d__32(int <>1__state) { }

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
	[SerializeField]
	private IdentifiedProperty<CharacterFMarkDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	public AssetReferenceT<CharacterMarkTexturesContent> _texturesContent; //Field offset: 0x18
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x20
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterMarkTexturesContent> <TexturesContent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private bool <Empty>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x40

	public private override bool Empty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CharacterFMarkDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override RarityItem Rare
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private NotInstantiateLoadedContent<Sprite> Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotInstantiateLoadedContent<CharacterMarkTexturesContent> TexturesContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterFMarkViewDescription() { }

	public override bool CanInteractWithSkin() { }

	[CompilerGenerated]
	public override bool get_Empty() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterFMarkDescription> get_Identified() { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterMarkTexturesContent> get_TexturesContent() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__32))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Empty(bool value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CharacterFMarkDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_TexturesContent(NotInstantiateLoadedContent<CharacterMarkTexturesContent> value) { }

}

