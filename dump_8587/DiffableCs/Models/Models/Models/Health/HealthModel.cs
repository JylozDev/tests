namespace Models.Models.Health;

public class HealthModel
{
	private readonly IPrimitiveData<Int32> _health; //Field offset: 0x10
	private readonly IPrimitiveModel<Boolean> _isDead; //Field offset: 0x18
	private readonly int _maxAmount; //Field offset: 0x20
	private readonly int _criticalHealth; //Field offset: 0x24

	public int Amount
	{
		 get { } //Length: 70
	}

	public bool IsCriticalHealth
	{
		 get { } //Length: 77
	}

	public bool IsDead
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsFull
	{
		 get { } //Length: 77
	}

	public int MaxAmount
	{
		 get { } //Length: 4
	}

	public float Ratio
	{
		 get { } //Length: 90
	}

	public HealthModel(IPrimitiveData<Int32> health, IPrimitiveModel<Boolean> isDead, int maxAmount, int criticalHealth) { }

	public void Damage(int damage) { }

	public int get_Amount() { }

	public bool get_IsCriticalHealth() { }

	public bool get_IsDead() { }

	public bool get_IsFull() { }

	public int get_MaxAmount() { }

	public float get_Ratio() { }

	public void Heal(int amount) { }

	public void set_IsDead(bool value) { }

	public void SetHealth(int value) { }

}

