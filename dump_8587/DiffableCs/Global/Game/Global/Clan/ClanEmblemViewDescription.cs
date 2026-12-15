namespace Game.Global.Clan;

public class ClanEmblemViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ClanEmblemDescription> <Identified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Sprite <Emblem>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Material <EmblemMaterial>k__BackingField; //Field offset: 0x28

	public private Sprite Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Material EmblemMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<ClanEmblemDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanEmblemViewDescription() { }

	[CompilerGenerated]
	public Sprite get_Emblem() { }

	[CompilerGenerated]
	public Material get_EmblemMaterial() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ClanEmblemDescription> get_Identified() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Emblem(Sprite value) { }

	[CompilerGenerated]
	private void set_EmblemMaterial(Material value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ClanEmblemDescription> value) { }

}

