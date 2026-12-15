namespace ClientCore.Replication.ReplicatedEntitiesEventsData;

public interface IReplicatedEntitiesEventsData
{

	public IEventsSet<EnteredEntityEventsData> Entered
	{
		 get { } //Length: 0
	}

	public IEventsSet<LeftEntityEventData> Left
	{
		 get { } //Length: 0
	}

	public IEventsSet<EnteredEntityEventsData> get_Entered() { }

	public IEventsSet<LeftEntityEventData> get_Left() { }

}

