namespace FlipFlopFreddy.Domain
{
    public interface IPuzzleCommand { }

    public sealed class StartPuzzle : IPuzzleCommand
    {
        public StartPuzzle(LevelDefinition level) => Level = level;
        public LevelDefinition Level { get; }
    }

    public sealed class CompletePreview : IPuzzleCommand { }

    public sealed class RequestPanelFlip : IPuzzleCommand
    {
        public RequestPanelFlip(PanelCoordinate coordinate) => Coordinate = coordinate;
        public PanelCoordinate Coordinate { get; }
    }

    public sealed class RestartPuzzle : IPuzzleCommand { }
}
