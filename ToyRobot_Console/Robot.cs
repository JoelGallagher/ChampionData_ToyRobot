namespace ToyRobot_Console
{
	public class Robot
	{
		public void Place(int x, int y, string facing)
		{
			X = x;
			Y = y;
			Facing = facing;
		}

		public int X { get; set; }

		public int Y { get; set; }

		public string Facing { get; set; }

		public string Report()
		{
			return $"{X},{Y},{Facing}";
		}

		public void Move()
		{
			switch (Facing)
			{
				case "NORTH":
					if (Y < Board.TableHeight) Y += 1;
					break;

				case "SOUTH":
					if (Y > 0) Y -= 1;
					break;

				case "EAST":
					if (X < Board.TableHeight) X += 1;
					break;

				case "WEST":
					if (X > 0) X -= 1;
					break;
			}
		}

		public void Left()
		{
			switch (Facing)
			{
				case "NORTH":
					Facing = "WEST";
					break;

				case "WEST":
					Facing = "SOUTH";
					break;

				case "SOUTH":
					Facing = "EAST";
					break;

				case "EAST":
					Facing = "NORTH";
					break;
			}
		}

		public void Right()
		{
			switch (Facing)
			{
				case "NORTH":
					Facing = "EAST";
					break;

				case "EAST":
					Facing = "SOUTH";
					break;

				case "SOUTH":
					Facing = "WEST";
					break;

				case "WEST":
					Facing = "NORTH";
					break;
			}
		}
	}
}