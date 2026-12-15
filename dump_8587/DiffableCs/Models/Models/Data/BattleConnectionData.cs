namespace Models.Data;

public class BattleConnectionData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Byte[]> <SessionGuid>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Host>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Port>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Token>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <EntityId>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<Int32> EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Host
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Port
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Byte[]> SessionGuid
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Token
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleConnectionData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_EntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Host() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Port() { }

	[CompilerGenerated]
	public IPrimitiveData<Byte[]> get_SessionGuid() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Token() { }

}

