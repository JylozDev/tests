namespace Game.Global.Party;

public class PartyMemberSlotColorDescription : ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <PartyMemberColor>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private IdentifiedProperty<PartyMemberSlotDescription> _identified; //Field offset: 0x18
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x20

	public private int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PaletteColor PartyMemberColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PartyMemberSlotColorDescription() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public PaletteColor get_PartyMemberColor() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Index(int value) { }

	[CompilerGenerated]
	private void set_PartyMemberColor(PaletteColor value) { }

}

