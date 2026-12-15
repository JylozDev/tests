namespace ClientCore.Replication.ReplicatedEntitiesEventsData;

public class ReplicatedEntitiesEventsData : IReplicatedEntitiesEventsData
{
	[CompilerGenerated]
	private readonly IEventsSet<EnteredEntityEventsData> <Entered>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IEventsSet<LeftEntityEventData> <Left>k__BackingField; //Field offset: 0x18

	public override IEventsSet<EnteredEntityEventsData> Entered
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IEventsSet<LeftEntityEventData> Left
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReplicatedEntitiesEventsData() { }

	[CompilerGenerated]
	public override IEventsSet<EnteredEntityEventsData> get_Entered() { }

	[CompilerGenerated]
	public override IEventsSet<LeftEntityEventData> get_Left() { }

}

