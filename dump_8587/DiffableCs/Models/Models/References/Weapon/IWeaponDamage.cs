namespace Models.References.Weapon;

[BinarySerializable]
public interface IWeaponDamage
{

	public IReadOnlyList<WeaponDamageInterval> Intervals
	{
		 get { } //Length: 0
	}

	public int MaxDamage
	{
		 get { } //Length: 0
	}

	public float MaxDamageDistance
	{
		 get { } //Length: 0
	}

	public float MaxRange
	{
		 get { } //Length: 0
	}

	public int Calculate(float range) { }

	public IReadOnlyList<WeaponDamageInterval> get_Intervals() { }

	public int get_MaxDamage() { }

	public float get_MaxDamageDistance() { }

	public float get_MaxRange() { }

}

