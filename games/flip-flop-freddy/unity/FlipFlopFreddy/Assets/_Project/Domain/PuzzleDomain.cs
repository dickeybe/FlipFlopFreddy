using System;
using System.Collections.Generic;

namespace FlipFlopFreddy.Domain
{
    public static class PuzzleDomain
    {
        public static CommandResult Start(StartPuzzle command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (command.Level == null) throw new ArgumentException("A level is required.", nameof(command));

            var started = new PreviewStarted(0, command.Level.Id);
            var state = new PuzzleState(
                command.Level,
                Array.Empty<PanelCoordinate>(),
                command.Level.InitialFlips,
                false,
                PuzzleStatus.Preview,
                1,
                new DomainEvent[] { started });
            return CommandResult.Accept(state, started);
        }

        public static CommandResult Execute(PuzzleState state, IPuzzleCommand command)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (command == null) throw new ArgumentNullException(nameof(command));

            if (command is CompletePreview) return ResolveCompletePreview(state);
            if (command is RequestPanelFlip request) return ResolveFlipRequest(state, request.Coordinate);
            if (command is RestartPuzzle) return Start(new StartPuzzle(state.Level));
            throw new ArgumentException($"Unsupported command type {command.GetType().Name}.", nameof(command));
        }

        private static CommandResult ResolveCompletePreview(PuzzleState state)
        {
            if (state.Status != PuzzleStatus.Preview)
                return CommandResult.Reject(state, CommandRejection.PuzzleNotAwaitingInput);

            var completed = new PreviewCompleted(state.NextEventSequence);
            return CommandResult.Accept(state.WithStatus(PuzzleStatus.AwaitingInput, completed), completed);
        }

        private static CommandResult ResolveFlipRequest(PuzzleState state, PanelCoordinate coordinate)
        {
            if (state.Status != PuzzleStatus.AwaitingInput)
                return CommandResult.Reject(state, CommandRejection.PuzzleNotAwaitingInput);
            if (!state.Level.BoardSize.Contains(coordinate))
                return CommandResult.Reject(state, CommandRejection.OutsideBoard);
            if (state.VisibilityAt(coordinate) == PanelVisibility.Revealed)
                return CommandResult.Reject(state, CommandRejection.PanelAlreadyRevealed);
            if (state.RemainingFlips == 0)
                return CommandResult.Reject(state, CommandRejection.NoFlipsRemaining);

            var content = state.Level.ContentAt(coordinate);
            var sequence = state.NextEventSequence;
            var events = new List<DomainEvent>
            {
                new PanelFlipRequested(sequence, coordinate),
                new FlipSpent(sequence + 1, state.RemainingFlips, state.RemainingFlips - 1),
                new PanelRevealed(sequence + 2, coordinate, content)
            };
            sequence += 3;

            var revealed = new[] { coordinate };
            var remainingFlips = state.RemainingFlips - 1;
            var hasKey = state.HasKey;

            switch (content)
            {
                case PanelContent.Empty:
                    events.Add(new ContentEffectApplied(sequence, coordinate, content));
                    sequence += 1;
                    break;
                case PanelContent.ExtraFlip:
                    events.Add(new ContentEffectApplied(sequence, coordinate, content));
                    events.Add(new FlipGranted(sequence + 1, remainingFlips, remainingFlips + 1, 1));
                    sequence += 2;
                    remainingFlips += 1;
                    break;
                case PanelContent.Key:
                    hasKey = true;
                    var exitCoordinate = state.ExitCoordinate;
                    var exitRevealed = state.VisibilityAt(exitCoordinate) == PanelVisibility.Revealed;
                    events.Add(new ContentEffectApplied(sequence, coordinate, content));
                    events.Add(new KeyCollected(sequence + 1, coordinate));
                    sequence += 2;
                    if (exitRevealed)
                    {
                        events.Add(new ExitUnlocked(sequence, exitCoordinate));
                        sequence += 1;
                    }
                    break;
                case PanelContent.Exit:
                    events.Add(new ContentEffectApplied(sequence, coordinate, content));
                    sequence += 1;
                    if (hasKey)
                    {
                        events.Add(new ExitUnlocked(sequence, coordinate));
                        sequence += 1;
                    }
                    else
                    {
                        events.Add(new ExitFoundLocked(sequence, coordinate));
                        sequence += 1;
                    }
                    break;
            }

            var won = hasKey &&
                      (content == PanelContent.Exit ||
                       (content == PanelContent.Key && state.VisibilityAt(state.ExitCoordinate) == PanelVisibility.Revealed));
            PuzzleStatus status;
            if (won)
            {
                status = PuzzleStatus.Won;
                events.Add(new PuzzleWon(sequence, remainingFlips));
            }
            else if (remainingFlips == 0)
            {
                status = PuzzleStatus.Lost;
                events.Add(new PuzzleLost(sequence));
            }
            else
            {
                status = PuzzleStatus.AwaitingInput;
            }

            var next = state.With(status, remainingFlips, hasKey, revealed, events);
            return CommandResult.Accept(next, events);
        }
    }
}
