namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity;

public sealed class AnimationCurveFormatter : IMessagePackFormatter<AnimationCurve>, IMessagePackFormatter
{

	public AnimationCurveFormatter() { }

	public override AnimationCurve Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, AnimationCurve value, IFormatterResolver formatterResolver) { }

}

