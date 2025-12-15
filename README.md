# Champion Data - ToyRobot

## This solution has 3 modes of interacting:
- Unit tests
- Manual 
- Commands.txt

### Unit Tests
Using xunit.net, there are 11 test cases in the ToyRobot_Tests project, UnitTests.cs file. After updating nuget packages, the tests suite should run with all tests passing.

### Manual 
Running the ToyRobot_Console project, choose A: Manual option and enter commands manualy. 
Type 'EXIT' to close

### Commands.txt
This file is included in the Visual Studio ToyRobot_Console project, and can be edited to modify robot commands. The program will iterate through all commands and output any feedback to the console.
Once completed the app will close.


## Technical Info
Written in C#, Visual Studio 2026, .Net 9.0

### Dependencies
- xunit.net v2.9.3


## TODO
Given more time, I would implement
- Graphical output in console showing position of robot in grid, with colours etc
- make better use of testing setup & teardown, common robot subject under test etc
- logging & exception handling

