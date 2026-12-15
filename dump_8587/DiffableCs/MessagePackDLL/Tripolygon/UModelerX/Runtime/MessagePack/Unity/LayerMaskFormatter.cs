namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class LayerMaskFormatter : IMessagePackFormatter<LayerMask>, IMessagePackFormatter
{

	public LayerMaskFormatter() { }

	public override LayerMask Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, LayerMask value, IFormatterResolver formatterResolver) { }

}

