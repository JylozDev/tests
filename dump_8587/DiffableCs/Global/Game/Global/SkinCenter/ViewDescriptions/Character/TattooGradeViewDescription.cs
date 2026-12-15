namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class TattooGradeViewDescription : ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private TattooPartType <TattooPartState>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private float <Rotation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <ForceBald>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x28

	public private bool ForceBald
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private RarityItem Rare
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private NotInstantiateLoadedContent<Sprite> Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TattooPartType TattooPartState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TattooGradeViewDescription() { }

	[CompilerGenerated]
	public bool get_ForceBald() { }

	[CompilerGenerated]
	public RarityItem get_Rare() { }

	[CompilerGenerated]
	public float get_Rotation() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	[CompilerGenerated]
	public TattooPartType get_TattooPartState() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_ForceBald(bool value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Rotation(float value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_TattooPartState(TattooPartType value) { }

}

