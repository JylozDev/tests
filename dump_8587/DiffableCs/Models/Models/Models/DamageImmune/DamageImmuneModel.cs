namespace Models.Models.DamageImmune;

public class DamageImmuneModel
{
	private readonly Dictionary<DamageTypeDescription, Int64> _immuneEndTs; //Field offset: 0x10

	public DamageImmuneModel() { }

	public bool IsImmuneTo(DamageTypeDescription damageType, long now) { }

	public void SetImmune(DamageTypeDescription damageType, long immuneEndTs) { }

}

