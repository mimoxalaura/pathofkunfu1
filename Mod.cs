using System;
using Newtonsoft.Json;

public abstract class Mod : IModable
{
	[JsonIgnore]
	public ModHandle Handle { get; set; }

	public string guid { get; set; }

	public static IModable New(ModHandle handle)
	{
		IModable modable = null;
		switch (handle.Type)
		{
		case ModType.Avatar:
			modable = new Mod_Avatar(handle);
			break;
		case ModType.Task:
			modable = new Mod_Task(handle);
			break;
		case ModType.World:
			modable = new Mod_World(handle);
			break;
		}
		if (modable != null)
		{
			modable.guid = Guid.NewGuid().ToString("N");
		}
		modable?.Init();
		return modable;
	}

	public Mod()
	{
	}

	public Mod(ModHandle handle)
	{
		Handle = handle;
	}

	public abstract void Init();

	public abstract void Load();

	public abstract void Save();

	public abstract void Dispose();

	public abstract bool IsLoadFinish();

	public bool IsOnProjEdit()
	{
		return Handle.ProjInfo != null;
	}
}
