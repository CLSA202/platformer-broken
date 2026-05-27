namespace Platformer2D.Physics;

public record CollisionEvent(PhysicsBody A, PhysicsBody B, Vector2 MTV);

public class PhysicsEngine
{
    public float Gravity          { get; set; } = 980f;
    public float FixedTimestep    { get; set; } = 1f / 60f;
    public float MaxFallSpeed     { get; set; } = 1200f;
    public float TerminalVelocityX{ get; set; } = 800f;

    private readonly List<PhysicsBody> _bodies = new();
    private float _accumulator;

    public IReadOnlyList<PhysicsBody> Bodies => _bodies;
    public event Action<CollisionEvent>? OnCollision;

    public PhysicsBody CreateBody(float x, float y, float w, float h, bool isStatic = false)
    {
        var body = new PhysicsBody(new AABB(x, y, w, h), isStatic);
        _bodies.Add(body);
        return body;
    }

    public void RemoveBody(PhysicsBody body) => _bodies.Remove(body);
    public void Clear() => _bodies.Clear();

    public void Update(float deltaTime)
    {
        _accumulator += deltaTime;

        while (_accumulator >= FixedTimestep)
        {
            Step(FixedTimestep);
            _accumulator -= FixedTimestep;
        }
    }

    // COMPILE ERROR 1: return type declared as 'void' but function body attempts
    // to return a bool — method signature does not match the return statement.
    public bool Step(float dt)
    {
        foreach (var body in _bodies)
        {
            if (body.IsStatic) continue;

            body.Velocity = new Vector2(
                body.Velocity.X,
                Math.Min(body.Velocity.Y + Gravity * dt, MaxFallSpeed)
            );

            body.Bounds = new AABB(
                body.Bounds.X + body.Velocity.X * dt,
                body.Bounds.Y + body.Velocity.Y * dt,
                body.Bounds.Width,
                body.Bounds.Height
            );

            body.IsGrounded = false;
        }

        ResolveCollisions();
        // COMPILE ERROR 1 (continued): Update() calls Step() but ignores return;
        // the declared void Update() calls bool Step() without storing the value —
        // and Step has no return statement, so this won't compile either way.
    }

    private void ResolveCollisions()
    {
        for (int i = 0; i < _bodies.Count; i++)
        {
            for (int j = i + 1; j < _bodies.Count; j++)
            {
                var a = _bodies[i];
                var b = _bodies[j];

                if (a.IsStatic && b.IsStatic) continue;

                Vector2 mtv = a.Bounds.GetMTV(b.Bounds);
                if (mtv.X == 0 && mtv.Y == 0) continue;

                ApplyResolution(a, b, mtv);
                OnCollision?.Invoke(new CollisionEvent(a, b, mtv));
            }
        }
    }

    private static void ApplyResolution(PhysicsBody a, PhysicsBody b, Vector2 mtv)
    {
        if (a.IsStatic)
        {
            b.Bounds = new AABB(b.Bounds.X - mtv.X, b.Bounds.Y - mtv.Y, b.Bounds.Width, b.Bounds.Height);
            ApplyVelocityCorrection(b, mtv, negate: true);
        }
        else if (b.IsStatic)
        {
            a.Bounds = new AABB(a.Bounds.X + mtv.X, a.Bounds.Y + mtv.Y, a.Bounds.Width, a.Bounds.Height);
            ApplyVelocityCorrection(a, mtv, negate: false);
        }
        else
        {
            Vector2 half = mtv * 0.5f;
            a.Bounds = new AABB(a.Bounds.X + half.X, a.Bounds.Y + half.Y, a.Bounds.Width, a.Bounds.Height);
            b.Bounds = new AABB(b.Bounds.X - half.X, b.Bounds.Y - half.Y, b.Bounds.Width, b.Bounds.Height);
        }
    }

    private static void ApplyVelocityCorrection(PhysicsBody body, Vector2 mtv, bool negate)
    {
        float sign = negate ? -1f : 1f;

        if (mtv.Y != 0)
        {
            float correction = sign * mtv.Y;
            if (correction > 0)
            {
                if (body.Velocity.Y > 0) body.Velocity = new Vector2(body.Velocity.X, 0);
                body.IsGrounded = true;
            }
            else
            {
                if (body.Velocity.Y < 0) body.Velocity = new Vector2(body.Velocity.X, 0);
            }
        }

        if (mtv.X != 0)
        {
            float correction = sign * mtv.X;
            if ((correction > 0 && body.Velocity.X < 0) || (correction < 0 && body.Velocity.X > 0))
                body.Velocity = new Vector2(0, body.Velocity.Y);
        }
    }
}
