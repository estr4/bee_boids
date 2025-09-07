using Godot;
using System;

[GlobalClass]
public partial class Beekeeper : CharacterBody2D
{
    [Export] public float MaxSpeed	{ get; set; } = 100.0f; // Pixels/s
    [Export] public float Acceleration	{ get; set; } = 450.0f; // Pixels/s^2
    [Export] public float MaxRot	{ get; set; } = 7.5f;	// Decide through feel

    public override void _PhysicsProcess(double delta)
    {
        _LookAtMouse();
        _UpdatePosition();
    }

    public float ExpDecay(float a, float b, float decay)
    {
        return (b + (a - b) * (float)Mathf.Exp(-decay * GetPhysicsProcessDeltaTime()));
    }

    // Unsolved Problem in computer Science: You cant subtract a Variant in C#
    public Vector2 ExpDecay(Vector2 a, Vector2 b, float decay)
    {
        return (b + (a - b) * (float)Mathf.Exp(-decay * GetPhysicsProcessDeltaTime()));
    }

    private Vector2 _Direction()
    {
        return Input.GetVector("__bk_left", "__bk_right", "__bk_up", "__bk_down");
    }

    private void _UpdatePosition()
    {
        Vector2 dir = _Direction();


        if (dir != Vector2.Zero)
        {
            Velocity = ExpDecay(Velocity, dir * MaxSpeed, Acceleration);
        }
        else
        {
	    float a = Acceleration * (float)GetPhysicsProcessDeltaTime();
            float newLen = Mathf.Max(0.0f, Velocity.Length() - a);
            Velocity = ExpDecay(Velocity, Velocity.Normalized() * newLen, Acceleration);
        }
	
        MoveAndSlide();
    }

    private void _LookAtMouse()
    {
        float angle = GetAngleTo(GetGlobalMousePosition());
        Rotation += ExpDecay(0.0f, angle, MaxRot);
    }
}
