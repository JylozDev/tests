namespace Models.Models.DefenseBlock;

public class DefenseBlockPrivateModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <BaseDefensePoints>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockDefenseModuleDescription> <DefenseModuleSlotsModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockSpecialModuleDescription> <SpecialModuleSlotsModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <DefensePointsModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <AlarmModuleCooldownEndTs>k__BackingField; //Field offset: 0x30

	public long AlarmModuleCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public int BaseDefensePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockDefenseModuleDescription> DefenseModuleSlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> DefensePointsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockSpecialModuleDescription> SpecialModuleSlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockPrivateModel(int id, DefenseBlockPrivateData data) { }

	public int CalculateModifierPoints() { }

	public void Clear() { }

	public bool ContainsSpecialModuleByType(DefenseBlockSpecialModuleTypeDescription type) { }

	[CompilerGenerated]
	public long get_AlarmModuleCooldownEndTs() { }

	[CompilerGenerated]
	public int get_BaseDefensePoints() { }

	[CompilerGenerated]
	public IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockDefenseModuleDescription> get_DefenseModuleSlotsModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_DefensePointsModel() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IPlotBuildingDefenseBlockModuleSlotsModel<DefenseBlockSpecialModuleDescription> get_SpecialModuleSlotsModel() { }

	public void Repair() { }

	[CompilerGenerated]
	public void set_AlarmModuleCooldownEndTs(long value) { }

}

