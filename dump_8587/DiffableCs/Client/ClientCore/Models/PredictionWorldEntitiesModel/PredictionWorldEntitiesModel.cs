namespace ClientCore.Models.PredictionWorldEntitiesModel;

public class PredictionWorldEntitiesModel : IPredictionWorldEntitiesModel
{
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x10
	private readonly Dictionary<Int32, BattleCharacterModel> _physicsPredictionBattleCharacters; //Field offset: 0x18
	private readonly Dictionary<Int32, CarModel> _cars; //Field offset: 0x20
	private readonly Dictionary<Int32, CarModel> _partialPredictionCars; //Field offset: 0x28
	private readonly Dictionary<Int32, HelicopterModel> _helicopters; //Field offset: 0x30
	private readonly Dictionary<Int32, HelicopterModel> _partialPredictionHelicopters; //Field offset: 0x38
	private readonly WorldEntitiesSetModel _anyPredictionEntities; //Field offset: 0x40
	private readonly WorldEntitiesSetModel _predictionEntities; //Field offset: 0x48
	private readonly WorldEntitiesSetModel _partialPredictionEntities; //Field offset: 0x50
	private readonly WorldEntitiesSetModel _physicsPredictionEntities; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Dictionary<Int32, BattleCharacterModel> <BattleCharacters>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Dictionary<Int32, BattleCharacterModel> <PhysicsPredictionBattleCharacters>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Dictionary<Int32, CarModel> <Cars>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Dictionary<Int32, CarModel> <PartialPredictionCars>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Dictionary<Int32, HelicopterModel> <Helicopters>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Dictionary<Int32, HelicopterModel> <PartialPredictionHelicopters>k__BackingField; //Field offset: 0x88

	public override IWorldEntitiesSetModel AnyPredictionEntities
	{
		 get { } //Length: 5
	}

	public override Dictionary<Int32, BattleCharacterModel> BattleCharacters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Dictionary<Int32, CarModel> Cars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Dictionary<Int32, HelicopterModel> Helicopters
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Dictionary<Int32, CarModel> PartialPredictionCars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IWorldEntitiesSetModel PartialPredictionEntities
	{
		 get { } //Length: 5
	}

	public override Dictionary<Int32, HelicopterModel> PartialPredictionHelicopters
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Dictionary<Int32, BattleCharacterModel> PhysicsPredictionBattleCharacters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IWorldEntitiesSetModel PhysicsPredictionEntities
	{
		 get { } //Length: 5
	}

	public override IWorldEntitiesSetModel PredictionEntities
	{
		 get { } //Length: 5
	}

	public PredictionWorldEntitiesModel() { }

	public override void AddBattleCharacter(int id, BattleCharacterModel model) { }

	public override void AddCar(int id, CarModel model) { }

	public override void AddHelicopter(int id, HelicopterModel model) { }

	public override void AddPartialPredictionCar(int id, CarModel model) { }

	public override void AddPartialPredictionHelicopter(int id, HelicopterModel model) { }

	public override void AddPhysicsPredictionBattleCharacter(int id, BattleCharacterModel model) { }

	public override IWorldEntitiesSetModel get_AnyPredictionEntities() { }

	[CompilerGenerated]
	public override Dictionary<Int32, BattleCharacterModel> get_BattleCharacters() { }

	[CompilerGenerated]
	public override Dictionary<Int32, CarModel> get_Cars() { }

	[CompilerGenerated]
	public override Dictionary<Int32, HelicopterModel> get_Helicopters() { }

	[CompilerGenerated]
	public override Dictionary<Int32, CarModel> get_PartialPredictionCars() { }

	public override IWorldEntitiesSetModel get_PartialPredictionEntities() { }

	[CompilerGenerated]
	public override Dictionary<Int32, HelicopterModel> get_PartialPredictionHelicopters() { }

	[CompilerGenerated]
	public override Dictionary<Int32, BattleCharacterModel> get_PhysicsPredictionBattleCharacters() { }

	public override IWorldEntitiesSetModel get_PhysicsPredictionEntities() { }

	public override IWorldEntitiesSetModel get_PredictionEntities() { }

	public override void RemoveBattleCharacter(int id) { }

	public override void RemoveCar(int id) { }

	public override void RemoveHelicopter(int id) { }

	public override void RemovePartialPredictionCar(int id) { }

	public override void RemovePartialPredictionHelicopter(int id) { }

	public override void RemovePhysicsPredictionBattleCharacter(int id) { }

}

