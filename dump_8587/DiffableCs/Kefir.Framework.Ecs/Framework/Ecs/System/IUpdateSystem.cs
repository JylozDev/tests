namespace Framework.Ecs.System;

[NullableContext(1)]
public interface IUpdateSystem
{

	public void Update(ITick tick) { }

}

