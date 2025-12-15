using ToyRobot_Console;
using Xunit;

namespace ToyRobot_Tests
{
	public class Tests
	{
		[Fact]
		public void GivenStartingDataWhenReportCorrectDataReturned()
		{
			// Arrange
			var robot = new Robot();
			var x = 2;
			var y = 3;
			var facing = Direction.NORTH;

			// Act
			robot.Place(x, y, facing);

			// Assert
			var report = robot.Report();
			Assert.Equal($"{x},{y},{facing}", report);
		}

		[Fact]
		public void GivenStartWhenMoveNorthThenCorrectMovementReported()
		{
			// Arrange
			var robot = new Robot();
			robot.Place(0, 0, Direction.NORTH);
			var report = robot.Report();
			Assert.Equal("0,0,NORTH", report);

			// Act
			robot.Move();

			// Assert
			report = robot.Report();
			Assert.Equal("0,1,NORTH", report);
		}

		// todo south east west, bring them into other tests

		/// <summary>
		/// Robot starts out 2 spaces from edge.
		/// | | R
		/// Moves west once, now on the edge.
		/// |R|
		/// Tries to move west again, no movement.
		/// |R|
		/// </summary>
		[Fact]
		public void GivenRobotOnLeftEdgeWhenMoveWestThenNoMovement()
		{
			// Arrange
			var robot = new Robot();
			robot.Place(1, 0, Direction.WEST);
			Assert.Equal("1,0,WEST", robot.Report());

			// Act
			robot.Move();
			Assert.Equal("0,0,WEST", robot.Report()); // confirm moved to edge
			robot.Move(); // try to move off table

			// Assert
			Assert.Equal("0,0,WEST", robot.Report()); // confirm no movement
		}

		/// <summary>
		/// This tests the other 3 edges in one go.
		/// </summary>
		[Fact]
		public void GivenRobotOnEdgesWhenMoveThenNoMovement()
		{
			// Bottom edge - SOUTH test
			var robot = new Robot();
			robot.Place(0, 0, Direction.SOUTH);
			Assert.Equal("0,0,SOUTH", robot.Report()); // confirm on southern edge
			robot.Move();
			Assert.Equal("0,0,SOUTH", robot.Report()); // confirm no movement

			// Right edge - EAST test
			robot.Place(Board.Width, 0, Direction.EAST);
			Assert.Equal("4,0,EAST", robot.Report()); // confirm on eastern edge
			robot.Move();
			Assert.Equal("4,0,EAST", robot.Report()); // confirm no movement

			// Top edge - NORTH test
			robot.Place(0, Board.Height, Direction.NORTH);
			Assert.Equal("0,4,NORTH", robot.Report()); // confirm on northern edge
			robot.Move();
			Assert.Equal("0,4,NORTH", robot.Report()); // confirm no movement
		}

		[Fact]
		public void GivenNorthFacingRobotWhenManyLeftsThenRobotRotates()
		{
			// Arrange
			var robot = new Robot();
			robot.Place(0, 0, Direction.NORTH);
			Assert.Equal("0,0,NORTH", robot.Report());

			// Act & Assert
			robot.Left();
			Assert.Equal("0,0,WEST", robot.Report());

			robot.Left();
			Assert.Equal("0,0,SOUTH", robot.Report());

			robot.Left();
			Assert.Equal("0,0,EAST", robot.Report());

			robot.Left();
			Assert.Equal("0,0,NORTH", robot.Report());
		}

		[Fact]
		public void GivenNorthFacingRobotWhenManyRightsThenRobotRotates()
		{
			// Arrange
			var robot = new Robot();
			robot.Place(0, 0, Direction.NORTH);
			Assert.Equal("0,0,NORTH", robot.Report());

			// Act & Assert
			robot.Right();
			Assert.Equal("0,0,EAST", robot.Report());
			robot.Right();
			Assert.Equal("0,0,SOUTH", robot.Report());
			robot.Right();
			Assert.Equal("0,0,WEST", robot.Report());
			robot.Right();
			Assert.Equal("0,0,NORTH", robot.Report());
		}

		[Fact]
		public void GivenRobotOffBoardWhenValidPlaceCalledThenRobotOnBoard()
		{
			// Arrange
			var robot = new Robot();
			Assert.False(robot.IsOnBoard());

			// Act
			robot.Place(2, 2, Direction.NORTH); // off the board
			Assert.Equal("2,2,NORTH", robot.Report());

			// Assert
			Assert.True(robot.IsOnBoard());
		}

		// tests 4 edges of bad placement
		[Fact]
		public void GivenRobotOffBoardWhenInvalidPlaceCalledThenRobotRemainsOffBoard()
		{
			// Arrange
			var robot = new Robot();
			Assert.False(robot.IsOnBoard());

			// Act - Test bad X
			robot.Place(-1, 2, Direction.NORTH); // invalid X, too low
			Assert.False(robot.IsOnBoard());
			robot.Place(Board.Width + 1, 2, Direction.NORTH); // invalid X, too wide
			Assert.False(robot.IsOnBoard());

			// Act - Test bad Y
			robot.Place(2, -1, Direction.NORTH); // invalid Y, too low
			Assert.False(robot.IsOnBoard());
			robot.Place(2, Board.Height + 1, Direction.NORTH); // invalid Y, too high
			Assert.False(robot.IsOnBoard());
		}

		[Fact]
		public void GivenRobotOffBoardWhenMoveCalledThenNoChange()
		{
			// Arrange
			var robot = new Robot();
			Assert.False(robot.IsOnBoard());

			// Act Assert - Move
			robot.Move();
			Assert.False(robot.IsOnBoard());
			Assert.Equal(string.Empty, robot.Report());
		}

		/// <summary>
		/// This assumes & asserts starting direction is NORTH.
		/// </summary>
		[Fact]
		public void GivenRobotOffBoardWhenRotatesCalledThenNoChangesInDirection()
		{
			// Arrange
			var robot = new Robot();
			Assert.False(robot.IsOnBoard());
			var direction = robot.Facing;
			Assert.Equal(Direction.NORTH, direction);

			// Act Assert - Left
			robot.Left();
			Assert.Equal(Direction.NORTH, robot.Facing);

			// Act Assert - Right
			robot.Right();
			Assert.Equal(Direction.NORTH, robot.Facing);
		}

		[Fact]
		public void Given2PlaceCommandsThenRobotReportsCorrectly()
		{
			// Arrange
			var robot = new Robot();
			robot.Place(0, 0, Direction.NORTH);
			Assert.Equal("0,0,NORTH", robot.Report());

			// Act - 2nd Place command
			robot.Place(3, 3, Direction.EAST);

			// Assert robot at new location
			Assert.Equal("3,3,EAST", robot.Report());
		}
	}
}