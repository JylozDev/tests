namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class KeyframeFormatter : IMessagePackFormatter<Keyframe>, IMessagePackFormatter
{

	public KeyframeFormatter() { }

	public override Keyframe Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Keyframe value, IFormatterResolver formatterResolver) { }

}

