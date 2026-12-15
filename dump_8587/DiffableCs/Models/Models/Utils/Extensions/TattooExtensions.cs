namespace Models.Utils.Extensions;

[Extension]
public static class TattooExtensions
{

	[Extension]
	public static int GetGradeIndexOrDefault(TattoosModel model, TattooDescription tattooDescription) { }

	private static bool IsTattooAvailableToUnlock(TattoosModel tattoosModel, TattooDescription tattooDescription, out int nextGradeIndex) { }

	public static bool TryGetNextTattooToUnlock(TattoosModel tattoosModel, out TattooDescription nextTattooDescription, out int nextGradeIndex) { }

}

