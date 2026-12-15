namespace Models.References.Grenade.GrenadeDamage;

[BinarySerializable]
public interface IGrenadeInstantDamage
{

	public float MaxRange
	{
		 get { } //Length: 0
	}

	public int Calculate(float range) { }

	public float get_MaxRange() { }

}

