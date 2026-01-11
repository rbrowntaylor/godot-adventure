using Godot;

namespace GodotAdventure.Abstracts
{
    /// <summary>
    /// Represents an object that can be interacted with.
    /// </summary>
    public abstract partial class KillableCharacter : CharacterBody2D
    {
        public abstract void Die();
        public abstract void Attack();
        public abstract void UpdateHPBar();
        public abstract void TakeDamage();
        public void PlayDamageSFX()
        {
            GetNode<AudioStreamPlayer2D>("DamageSFX").Play();
        }
    }
}