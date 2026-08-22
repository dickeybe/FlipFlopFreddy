using FlipFlopFreddy.Domain;

namespace FlipFlopFreddy.Application
{
    /// <summary>
    /// Contract for loading a level into a validated domain LevelDefinition.
    /// Implementations live in the Unity assembly; this interface is Unity-independent.
    /// </summary>
    public interface ILevelLoader
    {
        LevelDefinition Load();
    }
}
