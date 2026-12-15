namespace Models.HitBox.Extensions;

public static class BlendTreeNodeExtensions
{

	public static void LerpBonesDataWithoutNormalization(ReadOnlySpan<Int32> quaternionIndices, ReadOnlySpan<Int32> scalarIndices, int bonesDataSize, int boneDataSize, ReadOnlySpan<Single> leftBonesData, ReadOnlySpan<Single> rightBonesData, float leftWeight, float rightWeight, Span<Single> resultBonesData) { }

	public static void NormalizeBonesDataQuaternions(in Span<Single>& bonesData, int boneDataSize, int bonesDataSize, ReadOnlySpan<Int32> quaternionIndices) { }

}

