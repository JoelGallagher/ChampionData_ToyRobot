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
					Y += 1;
					break;

				case "SOUTH":
					Y -= 1;
					break;

				case "EAST":
					X += 1;
					break;

				case "WEST":
					X -= 1;
					break;
			}
		}
	}
}