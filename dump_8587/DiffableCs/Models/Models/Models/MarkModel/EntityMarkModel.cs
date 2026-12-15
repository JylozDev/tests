namespace Models.Models.MarkModel;

public class EntityMarkModel : IMarkModel
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x18
	[CompilerGenerated]
	private readonly MarkDescription <Description>k__BackingField; //Field offset: 0x20

	public override MarkDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		 get { } //Length: 70
	}

	public override bool IsActive
	{
		 get { } //Length: 127
	}

	public override long Ts
	{
		 get { } //Length: 70
	}

	public EntityMarkModel(MarkDescription description, EntityMarkData data) { }

	public override void Clear() { }

	[CompilerGenerated]
	public override MarkDescription get_Description() { }

	public int get_EntityId() { }

	public override bool get_IsActive() { }

	public override long get_Ts() { }

	public void Set(int entityId, long ts) { }

}

