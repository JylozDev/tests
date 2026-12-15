namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class CharacterMaskViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__41 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CharacterMaskViewDescription <>4__this; //Field offset: 0x28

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
		public <GetContentToLoad>d__41(int <>1__state) { }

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
	private IdentifiedProperty<CharacterMaskDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	public AssetReferenceT<CharacterMaskContent> _content; //Field offset: 0x18
	public AssetReferenceSprite Icon; //Field offset: 0x20
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterMaskContent> <Content>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x40
	public MaskType MaskType; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private bool <HideBeard>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[SerializeField]
	private bool <HideEyelashes>k__BackingField; //Field offset: 0x4D
	[SerializeField]
	private List<CharacterMaskHeadSettingsViewDescription> _masksHeadSettings; //Field offset: 0x50
	public readonly Dictionary<String, CharacterMaskHeadSettingsViewDescription> MaskHeadSettingsViewDescriptions; //Field offset: 0x58

	public private NotInstantiateLoadedContent<CharacterMaskContent> Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool Empty
	{
		 get { } //Length: 3
	}

	public private bool HideBeard
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HideEyelashes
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

	public IdentifiedProperty<CharacterMaskDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private override LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override RarityItem Rare
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private NotInstantiateLoadedContent<Sprite> Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterMaskViewDescription() { }

	public override bool CanInteractWithSkin() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterMaskContent> get_Content() { }

	public override bool get_Empty() { }

	[CompilerGenerated]
	public bool get_HideBeard() { }

	[CompilerGenerated]
	public bool get_HideEyelashes() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterMaskDescription> get_Identified() { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__41))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	[CompilerGenerated]
	private void set_Content(NotInstantiateLoadedContent<CharacterMaskContent> value) { }

	[CompilerGenerated]
	private void set_HideBeard(bool value) { }

	[CompilerGenerated]
	private void set_HideEyelashes(bool value) { }

	[CompilerGenerated]
	public void set_Identified(IdentifiedProperty<CharacterMaskDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	public void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

