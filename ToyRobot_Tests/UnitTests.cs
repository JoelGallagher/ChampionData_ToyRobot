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
			var facing = "NORTH";

			// Act
			robot.Place(x, y, facing);

			// Assert
			var report = robot.Report();
			Assert.Equal($"{x},{y},{facing}", report);
		}

		[Fact]
		public void GivenStart00NorthWhenMoveThenCorrectMovementReported()
		{
			// Arrange
			var robot = new Robot();
			robot.Place(0, 0, "NORTH");
			var report = robot.Report();
			Assert.Equal("0,0,NORTH", report);

			// Act
			robot.Move();

			// Assert
			report = robot.Report();
			Assert.Equal("0,1,NORTH", report);
		}
	}
}