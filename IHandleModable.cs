using System.Collections.Generic;

public interface IHandleModable
{
	Dictionary<ModType, IModable> modables { get; set; }

	void LoadModables();

	void ReleaseModables();

	bool AllModablesLoadFinish();

	IModable GenMod(ModType type);

	bool HasMod(ModType type);

	IModable GetMod(ModType type);
}
