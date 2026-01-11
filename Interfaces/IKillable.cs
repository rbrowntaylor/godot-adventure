namespace GodotAdventure.Interfaces
{
    /// <summary>
    /// Represents an object that can be interacted with.
    /// </summary>
    public interface IKillable
    {
        void Die();
        void Attack();
        void UpdateHPBar();
        void PlayDamageSFX();
    }
}