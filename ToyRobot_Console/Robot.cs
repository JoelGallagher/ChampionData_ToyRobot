namespace ToyRobot_Console
{
	public enum Direction
	{
		NORTH,
		SOUTH,
		EAST,
		WEST
	}

	public class Robot
	{
		public Robot()
		{
			Onboard = false;
		}

		public Direction Facing { get; set; }

		private int X { get; set; }

		private int Y { get; set; }

		public bool Onboard { get; set; }

		public void Left()
		{
			if (!Onboard)
			{
				Console.WriteLine("Ignoring Left command - Robot is not on the board");
				return;
			}

			switch (Facing)
			{
				case Direction.NORTH:
					Facing = Direction.WEST;
					break;

				case Direction.WEST:
					Facing = Direction.SOUTH;
					break;

				case Direction.SOUTH:
					Facing = Direction.EAST;
					break;

				case Direction.EAST:
					Facing = Direction.NORTH;
					break;

				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		public void Move()
		{
			if (!Onboard)
			{
				Console.WriteLine("Ignoring Move command - Robot is not on the board");
				return;
			}

			switch (Facing)
			{
				case Direction.NORTH:
					if (Y < Board.Height) Y += 1;
					break;

				case Direction.SOUTH:
					if (Y > 0) Y -= 1;
					break;

				case Direction.EAST:
					if (X < Board.Height) X += 1;
					break;

				case Direction.WEST:
					if (X > 0) X -= 1;
					break;

				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		public void Place(int x, int y, Direction facing)
		{
			if (x is < 0 or > Board.Width)
			{
				Console.WriteLine("Invalid X coordinate in Place command :" + x);
				return;
			}

			if (y is < 0 or > Board.Height)
			{
				Console.WriteLine("Invalid Y coordinate in Place command :" + y);
				return;
			}

			X = x;
			Y = y;
			Facing = facing;
			Onboard = true;
		}

		public string Report()
		{
			if (!Onboard)
			{
				Console.WriteLine("Ignoring Report command - Robot is not on the board");
				return string.Empty;
			}

			return $"{X},{Y},{Facing}";
		}

		public void Right()
		{
			if (!Onboard)
			{
				Console.WriteLine("Ignoring Right command - Robot is not on the board");
				return;
			}

			switch (Facing)
			{
				case Direction.NORTH:
					Facing = Direction.EAST;
					break;

				case Direction.EAST:
					Facing = Direction.SOUTH;
					break;

				case Direction.SOUTH:
					Facing = Direction.WEST;
					break;

				case Direction.WEST:
					Facing = Direction.NORTH;
					break;

				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		/// <summary>
		/// receives text command, parses it and calls relevant method
		/// </summary>
		/// <param name="command"></param>
		/// <exception cref="NotImplementedException"></exception>
		public void ProcessCommand(string command)
		{
			command = command.ToUpper();

			if (command == "MOVE")
				Move();
			else if (command == "LEFT")
				Left();
			else if (command == "RIGHT")
				Right();
			else if (command.StartsWith("PLACE"))
			{   // e.g. PLACE 0,0,NORTH (good)
				// PLACE 99,77,RUBBISH (bad)
				var coords = command.Substring(6).Split(','); // get text after PLACE and split by ,

				if (coords.Length == 3 &&
					int.TryParse(coords[0], out int x) &&
					int.TryParse(coords[1], out int y) &&
					Enum.TryParse(coords[2].ToUpper(), out Direction facing))
				{
					Place(x, y, facing);
				}
			}
			else if (command == "REPORT")
			{
				var report = Report();
				if (!string.IsNullOrEmpty(report))
					Console.WriteLine(report);
			}
			else
			{
				Console.WriteLine("Ignoring invalid command: " + command);
			}
		}
	}
}