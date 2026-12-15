namespace Game.Battle.Entities.Player.ProlongedActions;

public interface IInterruptAction
{

	public void Interrupt(BattleInputModel battleInputModel) { }

	public void UpdateInterruptData() { }

}

