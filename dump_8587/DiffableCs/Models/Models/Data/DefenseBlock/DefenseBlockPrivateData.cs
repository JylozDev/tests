namespace Models.Data.DefenseBlock;

public class DefenseBlockPrivateData : CompositeData
{
	[CompilerGenerated]
	private readonly DefenseBlockDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DefenseBlockDefenseModuleSlotsData <DefenseModuleSlots>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DefenseBlockSpecialModuleSlotsData <SpecialModuleSlots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DefensePoints>k__BackingField; //Field offset: 0x38

	public DefenseBlockDefenseModuleSlotsData DefenseModuleSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> DefensePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockSpecialModuleSlotsData SpecialModuleSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockPrivateData(DefenseBlockDescription description) { }

	public DefenseBlockPrivateData(DefenseBlockDescription description, DefenseBlockDefenseModuleSlotsData defenseModuleSlots, DefenseBlockSpecialModuleSlotsData specialModuleSlots, IPrimitiveData<Int32> defensePoints) { }

	[CompilerGenerated]
	public DefenseBlockDefenseModuleSlotsData get_DefenseModuleSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DefensePoints() { }

	[CompilerGenerated]
	public DefenseBlockDescription get_Description() { }

	[CompilerGenerated]
	public DefenseBlockSpecialModuleSlotsData get_SpecialModuleSlots() { }

}

