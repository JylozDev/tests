namespace Models.Models.BreakeColliderModel;

public class BreakColliderModel
{
	private readonly IPrimitiveData<Int64> _hitTs; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RequestModel<Int32> <Request>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <EntityId>k__BackingField; //Field offset: 0x20

	public long CooldownEndTs
	{
		 get { } //Length: 143
	}

	public private int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public long HitTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 143
	}

	public RequestModel<Int32> Request
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakColliderModel(IPrimitiveData<Int64> hitTs) { }

	public long get_CooldownEndTs() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public long get_HitTs() { }

	public bool get_IsActive() { }

	[CompilerGenerated]
	public RequestModel<Int32> get_Request() { }

	[CompilerGenerated]
	private void set_EntityId(int value) { }

	public void Start(long now, int colliderEntityId) { }

	public void Stop() { }

}

