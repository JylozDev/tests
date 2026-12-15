namespace Models.Models.PlayerObserver;

public class PlayerObserverModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PositionNoReplicationModel <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"X", "Y", "Z"})]
	private readonly RequestModel<ValueTuple`3<Single, Single, Single>> <SetPositionRequest>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly EntityAoiModel <AoiModel>k__BackingField; //Field offset: 0x28

	public EntityAoiModel AoiModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public PositionNoReplicationModel Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"X", "Y", "Z"})]
	public RequestModel<ValueTuple`3<Single, Single, Single>> SetPositionRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerObserverModel(int id, IReplicationGridLayers replicationGridLayers) { }

	[CompilerGenerated]
	public EntityAoiModel get_AoiModel() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public PositionNoReplicationModel get_Position() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`3<Single, Single, Single>> get_SetPositionRequest() { }

}

