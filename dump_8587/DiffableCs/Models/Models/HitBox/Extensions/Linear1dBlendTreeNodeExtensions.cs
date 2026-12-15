namespace Models.HitBox.Extensions;

public static class Linear1dBlendTreeNodeExtensions
{
	public const float WeightEps = 0,0001; //Field offset: 0x0

	public static Single[] CalculateIntervalInvLengths(ReadOnlySpan<Single> weights) { }

	public static void GetInterval(ReadOnlySpan<Single> weights, ReadOnlySpan<Single> intervalInvLengths, float weight, out int leftIndex, out int rightIndex, out float leftWeight, out float rightWeight) { }

}

