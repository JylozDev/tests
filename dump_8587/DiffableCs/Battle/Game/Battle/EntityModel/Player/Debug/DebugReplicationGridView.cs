namespace Game.Battle.EntityModel.Player.Debug;

public class DebugReplicationGridView : MonoBehaviour
{
	[SerializeField]
	private bool _midRangeDynamic; //Field offset: 0x20
	[SerializeField]
	private bool _longRangeDynamic; //Field offset: 0x21
	[SerializeField]
	private bool _shortRangeStatic; //Field offset: 0x22
	[SerializeField]
	private bool _longRangeStatic; //Field offset: 0x23
	private readonly Dictionary<ReplicationGridLayer, Boolean> _layers; //Field offset: 0x28

	public DebugReplicationGridView() { }

	public bool IsActive(ReplicationGridLayer replicationGridLayer) { }

	private void Update() { }

}

