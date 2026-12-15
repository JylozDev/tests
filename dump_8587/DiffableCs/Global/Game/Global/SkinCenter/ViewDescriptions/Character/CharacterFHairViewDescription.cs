namespace Game.Global.SkinCenter.ViewDescriptions.Character;

[DefaultMember("Item")]
public class CharacterFHairViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__47 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CharacterFHairViewDescription <>4__this; //Field offset: 0x28
		private MaskType type; //Field offset: 0x30
		public MaskType <>3__type; //Field offset: 0x34
		private IEnumerator<ILoadedContent> <>7__wrap1; //Field offset: 0x38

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
	private IdentifiedProperty<CharacterFHairDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private List<LODCharacterHairByMaskViewDescription> _hairsByMasks; //Field offset: 0x18
	private readonly Dictionary<MaskType, LODCharacterHairByMaskViewDescription> _lodsByMaskType; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <Empty>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private bool <HasExtraColor>k__BackingField; //Field offset: 0x38
	[SerializeField]
	public AssetReferenceT<Material> _baldMaterial; //Field offset: 0x40
	[SerializeField]
	public AssetReferenceSprite _icon; //Field offset: 0x48
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Material> <BaldMaterialContent>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private ReadOnlyCollection<LODCharacterHairByMaskViewDescription> <HairsByMasks>k__BackingField; //Field offset: 0x60

	public AssetReferenceT<Material> BaldMaterial
	{
		 get { } //Length: 5
	}

	public private NotInstantiateLoadedContent<Material> BaldMaterialContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override bool Empty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ReadOnlyCollection<LODCharacterHairByMaskViewDescription> HairsByMasks
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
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

	public private IdentifiedProperty<CharacterFHairDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LODCharacterHairByMaskViewDescription Item
	{
		 get { } //Length: 81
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

	public CharacterFHairViewDescription() { }

	public override bool CanInteractWithSkin() { }

	public AssetReferenceT<Material> get_BaldMaterial() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Material> get_BaldMaterialContent() { }

	[CompilerGenerated]
	public override bool get_Empty() { }

	[CompilerGenerated]
	public ReadOnlyCollection<LODCharacterHairByMaskViewDescription> get_HairsByMasks() { }

	[CompilerGenerated]
	public bool get_HasExtraColor() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterFHairDescription> get_Identified() { }

	public LODCharacterHairByMaskViewDescription get_Item(MaskType maskType) { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__47))]
	public IEnumerable<ILoadedContent> GetContentToLoad(MaskType type) { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BaldMaterialContent(NotInstantiateLoadedContent<Material> value) { }

	[CompilerGenerated]
	private void set_Empty(bool value) { }

	[CompilerGenerated]
	private void set_HairsByMasks(ReadOnlyCollection<LODCharacterHairByMaskViewDescription> value) { }

	[CompilerGenerated]
	private void set_HasExtraColor(bool value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CharacterFHairDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

	public bool TryGetValue(MaskType type, out LODCharacterHairByMaskViewDescription hairsByMask) { }

}

