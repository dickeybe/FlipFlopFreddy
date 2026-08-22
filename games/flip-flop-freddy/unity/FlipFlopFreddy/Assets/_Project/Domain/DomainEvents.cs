namespace FlipFlopFreddy.Domain
{
    public abstract class DomainEvent
    {
        protected DomainEvent(long sequence) => Sequence = sequence;
        public long Sequence { get; }
    }

    public sealed class PreviewStarted : DomainEvent
    {
        public PreviewStarted(long sequence, LevelId levelId) : base(sequence) => LevelId = levelId;
        public LevelId LevelId { get; }
    }

    public sealed class PreviewCompleted : DomainEvent
    {
        public PreviewCompleted(long sequence) : base(sequence) { }
    }
}
