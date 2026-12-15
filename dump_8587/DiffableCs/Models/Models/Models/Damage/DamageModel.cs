namespace Models.Models.Damage;

public class DamageModel
{
	private readonly DamageData _data; //Field offset: 0x10

	public long DamageTickIndex
	{
		 get { } //Length: 79
	}

	public KeyCollection<Int32, HitData> Keys
	{
		 get { } //Length: 77
	}

	public DamageModel(DamageData data) { }

	public void ClearBeforeTickIndex(long tickIndex) { }

	public void Get(int characterId, out int damage, out bool isHead, out bool isArmor, out bool isGrenade) { }

	public long get_DamageTickIndex() { }

	public KeyCollection<Int32, HitData> get_Keys() { }

	public void Set(long damageTickIndex) { }

	public void SetGrenadeHit(int battleCharacterId, bool isArmor) { }

	public void SetHit(int battleCharacterId, int damage, bool isHead, bool isArmor) { }

	private void SetHit(int battleCharacterId, int damage, bool isHead, bool isArmor, bool isGrenade) { }

}

