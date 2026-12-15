namespace Game.Global.SkinCenter.ViewDescriptions.Character;

[DefaultMember("Item")]
public class CharacterBeardViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__47 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CharacterBeardViewDescription <>4__this; //Field offset: 0x28
		private string headId; //Field offset: 0x30
		public string <>3__headId; //Field offset: 0x38
		private IEnumerator<ILoadedContent> <>7__wrap1; //Field offset: 0x40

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
		public <GetContentToLoad>d__47(int <>1__state) { }

		private void <>m__Finally1() { }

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
	private IdentifiedProperty<CharacterBeardDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private bool <Empty>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ReadOnlyCollection<CharacterBeardByHeadViewDescription> <List>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <HasExtraColor>k__BackingField; //Field offset: 0x30
	[SerializeField]
	public AssetReferenceT<CharacterBeardMaterialsContent> _materialsContent; //Field offset: 0x38
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x40
	[SerializeField]
	private List<CharacterBeardByHeadViewDescription> _list; //Field offset: 0x48
	private readonly Dictionary<String, CharacterBeardByHeadViewDescription> _dictionary; //Field offset: 0x50
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterBeardMaterialsContent> <MaterialsContent>k__BackingField; //Field offset: 0x60

	public private override bool Empty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HasExtraColor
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

	public private IdentifiedProperty<CharacterBeardDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterBeardByHeadViewDescription Item
	{
		 get { } //Length: 89
	}

	public CharacterBeardByHeadViewDescription Item
	{
		 get { } //Length: 83
	}

	public private ReadOnlyCollection<CharacterBeardByHeadViewDescription> List
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotInstantiateLoadedContent<CharacterBeardMaterialsContent> MaterialsContent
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

	public CharacterBeardViewDescription() { }

	public override bool CanInteractWithSkin() { }

	[CompilerGenerated]
	public override bool get_Empty() { }

	[CompilerGenerated]
	public bool get_HasExtraColor() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterBeardDescription> get_Identified() { }

	public CharacterBeardByHeadViewDescription get_Item(string id) { }

	public CharacterBeardByHeadViewDescription get_Item(CharacterHeadDescription description) { }

	[CompilerGenerated]
	public ReadOnlyCollection<CharacterBeardByHeadViewDescription> get_List() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterBeardMaterialsContent> get_MaterialsContent() { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__47))]
	public IEnumerable<ILoadedContent> GetContentToLoad(string headId) { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	[CompilerGenerated]
	private void set_Empty(bool value) { }

	[CompilerGenerated]
	private void set_HasExtraColor(bool value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CharacterBeardDescription> value) { }

	[CompilerGenerated]
	private void set_List(ReadOnlyCollection<CharacterBeardByHeadViewDescription> value) { }

	[CompilerGenerated]
	private void set_MaterialsContent(NotInstantiateLoadedContent<CharacterBeardMaterialsContent> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

	public bool TryGetValue(string id, out CharacterBeardByHeadViewDescription beard) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

