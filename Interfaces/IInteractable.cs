using Godot;

namespace GodotAdventure.Interfaces
{
    /// <summary>
    /// Represents an object that can be interacted with.
    /// </summary>
    public interface IInteractable
    {
        public ulong ActiveInstanceId { get; set; }
    }
}