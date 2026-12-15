namespace ClientCore.Utils.AverageValue;

public interface IAverageValue
{

	public void Add(long value) { }

	public void Clear() { }

	public float GetDeviation(float average) { }

	public bool TryGetAverage(out float average) { }

	public bool TryGetAverage(out float average, out int count) { }

}

