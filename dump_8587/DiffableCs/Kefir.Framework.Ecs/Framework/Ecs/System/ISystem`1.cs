namespace Framework.Ecs.System;

[NullableContext(1)]
public interface ISystem
{

	public void Add(int id, T component) { }

	public void Remove(int id) { }

}

