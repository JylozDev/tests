namespace Framework.Value.Stream;

public interface IStream
{

	public void BeginList(uint capacity) { }

	public void BeginMap(uint capacity) { }

	public void EndList() { }

	public void EndMap() { }

	public void Write(bool value) { }

	public void Write(byte value) { }

	public void Write(short value) { }

	public void Write(int value) { }

	public void Write(long value) { }

	public void Write(float value) { }

	public void Write(double value) { }

	[NullableContext(1)]
	public void Write(string value) { }

	public void Write(ReadOnlySpan<Byte> value) { }

	public void WriteNull() { }

}

