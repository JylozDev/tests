namespace ClientCore.Prediction.PredictionSimulation;

public interface IPredictionSimulation
{

	public void AddBattleCharacterAsPlayer(BattleCharacterModel model) { }

	public void AddBattleCharacterWithPhysicsPrediction(BattleCharacterModel model) { }

	public void AddCar(CarModel model) { }

	public void AddCarWithPartialPrediction(CarModel model) { }

	public void AddHelicopter(HelicopterModel model) { }

	public void AddHelicopterWithPartialPrediction(HelicopterModel model) { }

	public bool ContainsReconciliationVehicles() { }

	public bool IsAnyPredictionEntity(int entityId) { }

	public bool IsPartialPredictionEntity(int entityId) { }

	public bool IsPhysicsPredictionEntity(int entityId) { }

	public bool IsPredictionEntity(int entityId) { }

	public void Remove(int entityId) { }

	public void Simulate(long tickIndex) { }

}

