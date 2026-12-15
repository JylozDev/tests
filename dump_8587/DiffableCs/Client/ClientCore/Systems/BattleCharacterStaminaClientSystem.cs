namespace ClientCore.Systems;

public class BattleCharacterStaminaClientSystem : BattleCharacterStaminaSystem
{

	public BattleCharacterStaminaClientSystem() { }

	protected virtual void HandleDamage(int entityId, int damage, long now) { }

}

