namespace Models.Models.Cargo;

public class CargoModel
{
	private readonly IPrimitiveData<Int32> _rySector; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <SpawnTickIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoDescription <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ITransformModel <Transform>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPositionModel <InteractPositionModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ISimpleDotPhysicsSourceModel <PhysicsSource>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ISimpleDotPhysicsStateModel <PhysicsState>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly PhysicsAwakeObserverModel <PhysicsAwakeObserver>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <CumulativePoints>k__BackingField; //Field offset: 0x58

	public IPrimitiveModel<Int32> CumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IPositionModel InteractPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsAwakeObserverModel PhysicsAwakeObserver
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ISimpleDotPhysicsSourceModel PhysicsSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ISimpleDotPhysicsStateModel PhysicsState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RySector
	{
		 get { } //Length: 70
		 set { } //Length: 71
	}

	public IPrimitiveModel<Int32> SpawnTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITransformModel Transform
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoModel(int id, CargoDroppedData data) { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_CumulativePoints() { }

	[CompilerGenerated]
	public CargoDescription get_Description() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IPositionModel get_InteractPositionModel() { }

	[CompilerGenerated]
	public PhysicsAwakeObserverModel get_PhysicsAwakeObserver() { }

	[CompilerGenerated]
	public ISimpleDotPhysicsSourceModel get_PhysicsSource() { }

	[CompilerGenerated]
	public ISimpleDotPhysicsStateModel get_PhysicsState() { }

	public int get_RySector() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_SpawnTickIndex() { }

	[CompilerGenerated]
	public ITransformModel get_Transform() { }

	public void set_RySector(int value) { }

}

