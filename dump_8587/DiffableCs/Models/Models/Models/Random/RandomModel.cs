namespace Models.Models.Random;

public class RandomModel
{
	private readonly IPrimitiveData<Int64> _seed; //Field offset: 0x10

	public RandomModel(IPrimitiveData<Int64> seed) { }

	public bool CheckProbability(float probability) { }

	public float GetNextFloat() { }

	public int GetNextInt() { }

	public long GetNextLong() { }

}

