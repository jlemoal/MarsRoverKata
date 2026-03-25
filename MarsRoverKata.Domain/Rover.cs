namespace MarsRoverKata.Domain
{
    public enum Direction { North, East, South, West }

    public record Position(int X, int Y);

    public class Rover
    {
        public Position Position { get; private set; }
        public Direction Direction { get; private set; }

        public Rover(Position position, Direction direction)
        {
            Position = position;
            Direction = direction;
        }

        public void Execute(string commands)
        {
            // À implémenter ensemble !
            throw new NotImplementedException();
        }
    }
}
