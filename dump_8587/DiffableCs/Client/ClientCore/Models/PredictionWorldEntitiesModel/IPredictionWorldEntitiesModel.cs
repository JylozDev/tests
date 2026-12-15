namespace ClientCore.Models.PredictionWorldEntitiesModel;

public interface IPredictionWorldEntitiesModel
{

	public IWorldEntitiesSetModel AnyPredictionEntities
	{
		 get { } //Length: 0
	}

	public Dictionary<Int32, BattleCharacterModel> BattleCharacters
	{
		 get { } //Length: 0
	}

	public Dictionary<Int32, CarModel> Cars
	{
		 get { } //Length: 0
	}

	public Dictionary<Int32, HelicopterModel> Helicopters
	{
		 get { } //Length: 0
	}

	public Dictionary<Int32, CarModel> PartialPredictionCars
	{
		 get { } //Length: 0
	}

	public IWorldEntitiesSetModel PartialPredictionEntities
	{
		 get { } //Length: 0
	}

	public Dictionary<Int32, HelicopterModel> PartialPredictionHelicopters
	{
		 get { } //Length: 0
	}

	public Dictionary<Int32, BattleCharacterModel> PhysicsPredictionBattleCharacters
	{
		 get { } //Length: 0
	}

	public IWorldEntitiesSetModel PhysicsPredictionEntities
	{
		 get { } //Length: 0
	}

	public IWorldEntitiesSetModel PredictionEntities
	{
		 get { } //Length: 0
	}

	public void AddBattleCharacter(int id, BattleCharacterModel model) { }

	public void AddCar(int id, CarModel model) { }

	public void AddHelicopter(int id, HelicopterModel model) { }

	public void AddPartialPredictionCar(int id, CarModel model) { }

	public void AddPartialPredictionHelicopter(int id, HelicopterModel model) { }

	public void AddPhysicsPredictionBattleCharacter(int id, BattleCharacterModel model) { }

	public IWorldEntitiesSetModel get_AnyPredictionEntities() { }

	public Dictionary<Int32, BattleCharacterModel> get_BattleCharacters() { }

	public Dictionary<Int32, CarModel> get_Cars() { }

	public Dictionary<Int32, HelicopterModel> get_Helicopters() { }

	public Dictionary<Int32, CarModel> get_PartialPredictionCars() { }

	public IWorldEntitiesSetModel get_PartialPredictionEntities() { }

	public Dictionary<Int32, HelicopterModel> get_PartialPredictionHelicopters() { }

	public Dictionary<Int32, BattleCharacterModel> get_PhysicsPredictionBattleCharacters() { }

	public IWorldEntitiesSetModel get_PhysicsPredictionEntities() { }

	public IWorldEntitiesSetModel get_PredictionEntities() { }

	public void RemoveBattleCharacter(int id) { }

	public void RemoveCar(int id) { }

	public void RemoveHelicopter(int id) { }

	public void RemovePartialPredictionCar(int id) { }

	public void RemovePartialPredictionHelicopter(int id) { }

	public void RemovePhysicsPredictionBattleCharacter(int id) { }

}

