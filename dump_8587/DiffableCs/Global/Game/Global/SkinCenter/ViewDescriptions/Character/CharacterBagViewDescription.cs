namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class CharacterBagViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified, ILoadedContentScope
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__54 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CharacterBagViewDescription <>4__this; //Field offset: 0x28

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
		public <GetContentToLoad>d__54(int <>1__state) { }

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
	private IdentifiedProperty<CharacterBagDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private int <StrapBoneId>k__BackingField; //Field offset: 0x28
	[SerializeField]
	public AssetReferenceT<CharacterBagContent> _content; //Field offset: 0x30
	[SerializeField]
	private AssetReferenceSprite _iconBagMale; //Field offset: 0x38
	[SerializeField]
	private AssetReferenceSprite _iconBagFemale; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <BagPositionOffset>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <BagEulerAngles>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <KeychainPositionOffset>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterBagContent> <Content>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <SpriteBagOnMale>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <SpriteBagOnFemale>k__BackingField; //Field offset: 0x80
	private ILoadedContent[] _loadedContentScope; //Field offset: 0x88

	public private Vector3 BagEulerAngles
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 BagPositionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private NotInstantiateLoadedContent<CharacterBagContent> Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private override ILoadedContent[] Content.ContentWrappers.ILoadedContentScope.Content
	{
		private get { } //Length: 8
	}

	public override bool Empty
	{
		 get { } //Length: 3
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CharacterBagDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector3 KeychainPositionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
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

	public private NotInstantiateLoadedContent<Sprite> SpriteBagOnFemale
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private NotInstantiateLoadedContent<Sprite> SpriteBagOnMale
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int StrapBoneId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public CharacterBagViewDescription() { }

	public override bool CanInteractWithSkin() { }

	private override ILoadedContent[] Content.ContentWrappers.ILoadedContentScope.get_Content() { }

	private override LoadedContent<Sprite> Game.Global.SkinCenter.ViewDescriptions.Base.ISkinCenterCellViewDescription.GetIconBySexData(CharacterSexDescription sexData) { }

	[CompilerGenerated]
	public Vector3 get_BagEulerAngles() { }

	[CompilerGenerated]
	public Vector3 get_BagPositionOffset() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterBagContent> get_Content() { }

	public override bool get_Empty() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterBagDescription> get_Identified() { }

	[CompilerGenerated]
	public Vector3 get_KeychainPositionOffset() { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_SpriteBagOnFemale() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_SpriteBagOnMale() { }

	[CompilerGenerated]
	public int get_StrapBoneId() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__54))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	[CompilerGenerated]
	private void set_BagEulerAngles(Vector3 value) { }

	[CompilerGenerated]
	private void set_BagPositionOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_Content(NotInstantiateLoadedContent<CharacterBagContent> value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CharacterBagDescription> value) { }

	[CompilerGenerated]
	private void set_KeychainPositionOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_SpriteBagOnFemale(NotInstantiateLoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_SpriteBagOnMale(NotInstantiateLoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_StrapBoneId(int value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

