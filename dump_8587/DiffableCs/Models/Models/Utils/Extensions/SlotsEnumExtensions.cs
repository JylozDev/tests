namespace Models.Utils.Extensions;

public static class SlotsEnumExtensions
{

	public static ReadOnlyEnum<TSlot> BuildSlotsEnum(ReadOnlyEnum<TSlotsSource> slotsSourceDescriptions, Func<TSlotsSource, Int32> getSlotsCount, Func<String, Int32, TSlot> buildSlot) { }

}

