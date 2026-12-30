using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
    [Export]
    private float Health { get; set; }

    private void TakeDamage(float damage)
    {
        ((AnimationPlayer)GetNode("AnimationPlayer")).Play("take_damage");
        Health -= damage;
        if (Health <= 0.0)
        {
            QueueFree();
        }
    }
}
