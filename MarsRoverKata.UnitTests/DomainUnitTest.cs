using FluentAssertions;
using MarsRoverKata.Domain;

namespace MarsRoverKata.UnitTests
{
    public class DomainUnitTest
    {
        [Fact]
        public void Initial_position_should_be_set_correctly()
        {
            // Arrange
            var initialPosition = new Position(0, 0);
            var initialDirection = Direction.North;

            // Act
            var rover = new Rover(initialPosition, initialDirection);

            // Assert
            rover.Position.Should().Be(new Position(0, 0));
            rover.Direction.Should().Be(Direction.North);
        }

        [Fact]
        public void Empty_command_should_not_move_rover()
        {
            // Arrange
            var rover = new Rover(new Position(0, 0), Direction.North);

            // Act
            rover.Execute("");

            // Assert
            rover.Position.Should().Be(new Position(0, 0));
        }
    }
}
