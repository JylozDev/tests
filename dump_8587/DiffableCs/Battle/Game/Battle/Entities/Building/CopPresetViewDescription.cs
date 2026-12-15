namespace Game.Battle.Entities.Building;

public class CopPresetViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CopPresetDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <PresetName>k__BackingField; //Field offset: 0x18

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CopPresetDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString PresetName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CopPresetViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CopPresetDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_PresetName() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CopPresetDescription> value) { }

	[CompilerGenerated]
	private void set_PresetName(LocalizedString value) { }

}

