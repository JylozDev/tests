namespace Core;

internal class JsonValueStream : IStream
{
	private enum ContainerState : int
	{
		Array = 0,
		ObjectKey = 1,
		ObjectValue = 2,
	}

	private readonly Utf8JsonWriter _writer; //Field offset: 0x10
	private readonly Stack<ContainerState> _containers; //Field offset: 0x18

	private bool IsObjectKey
	{
		private get { } //Length: 104
	}

	public JsonValueStream(Utf8JsonWriter writer) { }

	public override void BeginList(uint capacity) { }

	public override void BeginMap(uint capacity) { }

	private void BeginValue() { }

	public override void EndList() { }

	public override void EndMap() { }

	private bool get_IsObjectKey() { }

	public override void Write(int value) { }

	public override void Write(long value) { }

	public override void Write(float value) { }

	public override void Write(double value) { }

	public override void Write(ReadOnlySpan<Byte> value) { }

	public override void Write(byte value) { }

	public override void Write(bool value) { }

	public override void Write(short value) { }

	public override void Write(string value) { }

	public override void WriteNull() { }

}

