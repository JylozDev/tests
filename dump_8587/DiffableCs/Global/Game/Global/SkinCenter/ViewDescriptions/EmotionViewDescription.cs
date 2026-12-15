namespace Game.Global.SkinCenter.ViewDescriptions;

public class EmotionViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified, ILoadedContentScope
{
	internal class EmotionAnimationReference : ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _emotionAnimationPrecast; //Field offset: 0x10
		[SerializeField]
		private AssetReference _emotionAnimationCast; //Field offset: 0x18
		[CompilerGenerated]
		private NotInstantiateLoadedContent<AnimationClip> <PrecastClip>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private NotInstantiateLoadedContent<AnimationClip> <CastClip>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x30

		public private NotInstantiateLoadedContent<AnimationClip> CastClip
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private override ILoadedContent[] Content
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private NotInstantiateLoadedContent<AnimationClip> PrecastClip
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public EmotionAnimationReference() { }

		[CompilerGenerated]
		public NotInstantiateLoadedContent<AnimationClip> get_CastClip() { }

		[CompilerGenerated]
		public override ILoadedContent[] get_Content() { }

		[CompilerGenerated]
		public NotInstantiateLoadedContent<AnimationClip> get_PrecastClip() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		[CompilerGenerated]
		private void set_CastClip(NotInstantiateLoadedContent<AnimationClip> value) { }

		[CompilerGenerated]
		private void set_Content(ILoadedContent[] value) { }

		[CompilerGenerated]
		private void set_PrecastClip(NotInstantiateLoadedContent<AnimationClip> value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<EmotionDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private int <AnimationIndex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private int <SkinCenterAnimationIndex>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private Event <StartEmotion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EmotionAnimationReference <EmotionMan>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EmotionAnimationReference <EmotionWoman>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x48
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x58

	public private int AnimationIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EmotionAnimationReference EmotionMan
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EmotionAnimationReference EmotionWoman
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

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<EmotionDescription> Identified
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

	public private int SkinCenterAnimationIndex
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

	public private Event StartEmotion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public EmotionViewDescription() { }

	public override bool CanInteractWithSkin() { }

	[CompilerGenerated]
	public int get_AnimationIndex() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public EmotionAnimationReference get_EmotionMan() { }

	[CompilerGenerated]
	public EmotionAnimationReference get_EmotionWoman() { }

	public override bool get_Empty() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<EmotionDescription> get_Identified() { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public int get_SkinCenterAnimationIndex() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	[CompilerGenerated]
	public Event get_StartEmotion() { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AnimationIndex(int value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_EmotionMan(EmotionAnimationReference value) { }

	[CompilerGenerated]
	private void set_EmotionWoman(EmotionAnimationReference value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<EmotionDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_SkinCenterAnimationIndex(int value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_StartEmotion(Event value) { }

}

