namespace Models.References.WeightItems;

[Extension]
public static class WeightItemBinarySerializer
{

	[Extension]
	public static bool TryReadWeightItem(IBinaryReadStream stream0, ReadOnlyEnum<T> TEnum, out WeightItem<T>& value0) { }

	[Extension]
	public static void WriteWeightItem(IBinaryWriteStream stream0, WeightItem<T> value) { }

}

