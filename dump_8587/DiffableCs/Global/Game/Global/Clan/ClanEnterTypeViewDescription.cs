namespace Game.Global.Clan;

public class ClanEnterTypeViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ClanEnterTypeDescription> <Identified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <PaletteColor>k__BackingField; //Field offset: 0x28

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<ClanEnterTypeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor PaletteColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanEnterTypeViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ClanEnterTypeDescription> get_Identified() { }

	[CompilerGenerated]
	public PaletteColor get_PaletteColor() { }

	[CompilerGenerated]
	public LocalizedString get_Type() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ClanEnterTypeDescription> value) { }

	[CompilerGenerated]
	private void set_PaletteColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_Type(LocalizedString value) { }

}

