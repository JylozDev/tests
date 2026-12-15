namespace DevToDev.Core.External.Tools.Inject.Exceptions;

internal static class ExceptionFormatter
{

	public static string BindingNotFound(Type type, string key) { }

	public static string BindingWithSameTargetTypeAlreadyBound(Type type) { }

	public static string CouldNotResolveBinding(Type type) { }

	public static string ModulesWithNullOrEmptyNamesAreNotSupported(Type type) { }

	public static string ModuleWithSameNameIsAlreadyLoaded(IInjectModule newModule, IInjectModule existingModule) { }

	public static string NoSuchTargetTypeRegistered(Type targetType) { }

}

