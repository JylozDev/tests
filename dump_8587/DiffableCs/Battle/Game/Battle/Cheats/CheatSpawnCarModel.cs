namespace Game.Battle.Cheats;

public class CheatSpawnCarModel
{
	private bool _isNeedSpawn; //Field offset: 0x10
	private bool _isRequested; //Field offset: 0x11
	[CompilerGenerated]
	private CarDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CheatSpawnVehicleTransformType <TransformType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Vector3 <CustomPosition>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private Quaternion <CustomOrientation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private CarUpgradesInfo <UpgradesInfo>k__BackingField; //Field offset: 0x40

	public Quaternion CustomOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 CustomPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public CarDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsNeedSpawn
	{
		 get { } //Length: 5
	}

	public bool IsRequested
	{
		 get { } //Length: 5
	}

	public CheatSpawnVehicleTransformType TransformType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public CarUpgradesInfo UpgradesInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CheatSpawnCarModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public Quaternion get_CustomOrientation() { }

	[CompilerGenerated]
	public Vector3 get_CustomPosition() { }

	[CompilerGenerated]
	public CarDescription get_Description() { }

	public bool get_IsNeedSpawn() { }

	public bool get_IsRequested() { }

	[CompilerGenerated]
	public CheatSpawnVehicleTransformType get_TransformType() { }

	[CompilerGenerated]
	public CarUpgradesInfo get_UpgradesInfo() { }

	[CompilerGenerated]
	public void set_CustomOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_CustomPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_Description(CarDescription value) { }

	[CompilerGenerated]
	public void set_TransformType(CheatSpawnVehicleTransformType value) { }

	[CompilerGenerated]
	public void set_UpgradesInfo(CarUpgradesInfo value) { }

	public void SetRequested() { }

	public void Spawn() { }

}

