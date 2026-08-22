namespace FlipFlopFreddy.Domain
{
    public enum PanelContent
    {
        Empty,
        ExtraFlip,
        Key,
        Exit
    }

    public enum PanelVisibility
    {
        Concealed,
        Revealed
    }

    public enum PuzzleStatus
    {
        Preview,
        AwaitingInput,
        Resolving,
        Won,
        Lost
    }

    public enum CommandRejection
    {
        None,
        OutsideBoard,
        PanelAlreadyRevealed,
        PuzzleNotAwaitingInput,
        NoFlipsRemaining
    }
}
