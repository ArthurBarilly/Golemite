using System;

public interface IDamageable
{
    void TakeDamage(int amount);
    void ApplyEffect(IEffect<IDamageable> effect);
}