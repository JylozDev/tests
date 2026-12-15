namespace Game.Battle.Entities.VigilantNPC;

public class NpcViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<NPCDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private MapMarkerType <MapMarkerType>k__BackingField; //Field offset: 0x18

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<NPCDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MapMarkerType MapMarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public NpcViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<NPCDescription> get_Identified() { }

	[CompilerGenerated]
	public MapMarkerType get_MapMarkerType() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<NPCDescription> value) { }

	[CompilerGenerated]
	private void set_MapMarkerType(MapMarkerType value) { }

}

