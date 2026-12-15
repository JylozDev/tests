namespace Models.References.Replication;

public class ReplicationGridLayers : IReplicationGridLayers, IEnumerable<ReplicationGridLayer>, IEnumerable
{
	private readonly HashSet<ReplicationGridLayer> _layers; //Field offset: 0x10

	public ReplicationGridLayers(BattleModeDescription battleMode, LocationDescription location) { }

	public override IEnumerator<ReplicationGridLayer> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

