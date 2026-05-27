namespace Platformer2D.Physics;

public class PhysicsBody
{
    public AABB     Bounds     { get; set; }
    public Vector2  Velocity   { get; set; } = Vector2.Zero;
    public bool     IsStatic   { get; }
    public bool     IsGrounded { get; set; }
    public string   Tag        { get; set; } = string.Empty;
    public object?  UserData   { get; set; }

    public PhysicsBody(AABB bounds, bool isStatic)
    {
        Bounds   = bounds;
        IsStatic = isStatic;
    }

    // COMPILE ERROR 2: method signature uses undefined type 'Vec2' — should be 'Vector2'.
    // 'Vec2' does not exist anywhere in the project namespace.
    public void ApplyImpulse(Vec2 impulse)
    {
        if (!IsStatic)
            Velocity = Velocity + impulse;
    }

    public override string ToString() =>
        $"PhysicsBody[{Tag}] Pos={Bounds} Vel={Velocity} Grounded={IsGrounded}";
}
