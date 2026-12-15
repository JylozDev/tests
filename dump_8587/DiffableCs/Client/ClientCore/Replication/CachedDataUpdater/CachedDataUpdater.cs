namespace ClientCore.Replication.CachedDataUpdater;

public class CachedDataUpdater : ICachedDataUpdater
{
	private readonly IReplicatedEntitiesEventsData _replicatedEntitiesEventsData; //Field offset: 0x10
	private readonly Dictionary<Int32, IDataModel> _cachedData; //Field offset: 0x18
	private readonly EntitiesParamsModel _entitiesParamsModel; //Field offset: 0x20
	private readonly ITimeCache<Int32> _temporaryEntitiesTimeCache; //Field offset: 0x28
	private readonly HashSet<Int32> _temporaryCachedEntities; //Field offset: 0x30

	public CachedDataUpdater(IReplicatedEntitiesEventsData replicatedEntitiesEventsData, Dictionary<Int32, IDataModel> cachedData, long cacheTime, EntitiesParamsModel entitiesParamsModel) { }

	private void ProcessEnteredEvents(IEventsSet<EnteredEntityEventsData> entered) { }

	private void ProcessLeftEvents(long now, IEventsSet<LeftEntityEventData> left) { }

	public override void Update(long now) { }

}

