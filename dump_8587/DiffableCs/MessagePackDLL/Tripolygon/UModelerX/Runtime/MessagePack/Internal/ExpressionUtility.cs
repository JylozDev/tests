namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

public static class ExpressionUtility
{

	public static FieldInfo GetFieldInfo(Expression<Func`2<T, TR>> expression) { }

	private static MemberInfo GetMemberInfoCore(Expression<T> source) { }

	public static MethodInfo GetMethodInfo(Expression<Func`1<T>> expression) { }

	public static MethodInfo GetMethodInfo(Expression<Action> expression) { }

	public static MethodInfo GetMethodInfo(Expression<Func`2<T, TR>> expression) { }

	public static MethodInfo GetMethodInfo(Expression<Action`1<T>> expression) { }

	public static MethodInfo GetMethodInfo(Expression<Func`3<T, TArg1, TR>> expression) { }

	private static MethodInfo GetMethodInfoCore(LambdaExpression expression) { }

	public static PropertyInfo GetPropertyInfo(Expression<Func`2<T, TR>> expression) { }

}

