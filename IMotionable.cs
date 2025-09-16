using System.Drawing;

public interface IMotionable
{
	int id { get; set; }

	Point GetPoint();

	int GetMapId();

	bool CanMotion();
}
