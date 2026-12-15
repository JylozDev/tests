namespace Models.References.Debt;

public class DebtComputedConfig
{
	private readonly HashSet<CharacterBodyDescription> _rewardBodySkins; //Field offset: 0x10
	private readonly HashSet<CharacterFBodyDescription> _rewardFBodySkins; //Field offset: 0x18

	public DebtComputedConfig(References references) { }

	public bool IsRewardSkin(CharacterBodyDescription skin) { }

	public bool IsRewardSkin(CharacterFBodyDescription skin) { }

}

