namespace Models.Data;

public class HitData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Damage>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsHead>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsArmor>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsGrenade>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Int32> Damage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsArmor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsGrenade
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsHead
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HitData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Damage() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsArmor() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsGrenade() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsHead() { }

}

