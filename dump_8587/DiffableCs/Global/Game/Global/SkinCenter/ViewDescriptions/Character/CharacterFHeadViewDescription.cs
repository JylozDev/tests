namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class CharacterFHeadViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified, ISkinCenterSkinCellWithColorViewDescription
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__62 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CharacterFHeadViewDescription <>4__this; //Field offset: 0x28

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
		public <GetContentToLoad>d__62(int <>1__state) { }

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
	private IdentifiedProperty<CharacterFHeadDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	public AssetReferenceT<CharacterHeadContent> _content; //Field offset: 0x18
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CharacterSkinColorsViewDescription <SkinColors>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private NotInstantiateLoadedContent<CharacterHeadContent> <Content>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <EyeLeft>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <EyeRight>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <EyelidPositionOffset>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Header("Skin Center Pose")]
	[SerializeField]
	private Quaternion <NeckRotationOffset>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[SerializeField]
	private Quaternion <HeadRotationOffset>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <EyesLookAtOffset>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <EyelidsLookAtOffset>k__BackingField; //Field offset: 0xA0

	public private NotInstantiateLoadedContent<CharacterHeadContent> Content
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

	public private Vector3 EyeLeft
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 EyelidPositionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 EyelidsLookAtOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Vector3 EyeRight
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 EyesLookAtOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Quaternion HeadRotationOffset
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		private set { } //Length: 11
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CharacterFHeadDescription> Identified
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

	public private Quaternion NeckRotationOffset
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override RarityItem Rare
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override CharacterSkinColorsViewDescription SkinColors
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotInstantiateLoadedContent<Sprite> Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterFHeadViewDescription() { }

	public override bool CanInteractWithSkin() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<CharacterHeadContent> get_Content() { }

	public override bool get_Empty() { }

	[CompilerGenerated]
	public Vector3 get_EyeLeft() { }

	[CompilerGenerated]
	public Vector3 get_EyelidPositionOffset() { }

	[CompilerGenerated]
	public Vector3 get_EyelidsLookAtOffset() { }

	[CompilerGenerated]
	public Vector3 get_EyeRight() { }

	[CompilerGenerated]
	public Vector3 get_EyesLookAtOffset() { }

	[CompilerGenerated]
	public Quaternion get_HeadRotationOffset() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterFHeadDescription> get_Identified() { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public Quaternion get_NeckRotationOffset() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public override CharacterSkinColorsViewDescription get_SkinColors() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__62))]
	public IEnumerable<ILoadedContent> GetContentToLoad() { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Content(NotInstantiateLoadedContent<CharacterHeadContent> value) { }

	[CompilerGenerated]
	private void set_EyeLeft(Vector3 value) { }

	[CompilerGenerated]
	private void set_EyelidPositionOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_EyelidsLookAtOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_EyeRight(Vector3 value) { }

	[CompilerGenerated]
	private void set_EyesLookAtOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_HeadRotationOffset(Quaternion value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CharacterFHeadDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NeckRotationOffset(Quaternion value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_SkinColors(CharacterSkinColorsViewDescription value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

}

