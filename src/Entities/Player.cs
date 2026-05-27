using Platformer2D.Physics;
using Platformer2D.Animation;

namespace Platformer2D.Entities;

public enum PlayerState { Idle, Running, Jumping, Falling, Dead }

public class Player
{
    public float MoveSpeed  { get; set; } = 280f;
    public float JumpForce  { get; set; } = -560f;

    public PhysicsBody         Body      { get; }
    public AnimationController Animator  { get; } = new();

    public PlayerState State   { get; private set; } = PlayerState.Idle;
    public bool        FaceLeft{ get; private set; }
    public bool        IsAlive { get; private set; } = true;

    public Player(PhysicsBody body)
    {
        Body = body;
        Body.Tag = "player";

        Animator.AddClip(new AnimationClip
        {
            Name   = "idle",
            Frames = new() { new() { SpriteIndex = 0, Duration = 0.5f },
                             new() { SpriteIndex = 1, Duration = 0.5f } }
        });
        Animator.AddClip(new AnimationClip
        {
            Name   = "run",
            Frames = new() { new() { SpriteIndex = 2, Duration = 0.1f },
                             new() { SpriteIndex = 3, Duration = 0.1f },
                             new() { SpriteIndex = 4, Duration = 0.1f },
                             new() { SpriteIndex = 5, Duration = 0.1f } }
        });
        Animator.AddClip(new AnimationClip
        {
            Name   = "jump",
            Loop   = false,
            Frames = new() { new() { SpriteIndex = 6, Duration = 0.15f } }
        });
        Animator.AddClip(new AnimationClip
        {
            Name   = "fall",
            Frames = new() { new() { SpriteIndex = 7, Duration = 0.2f } }
        });
        Animator.AddClip(new AnimationClip
        {
            Name   = "dead",
            Loop   = false,
            Frames = new() { new() { SpriteIndex = 8, Duration = 0.1f },
                             new() { SpriteIndex = 9, Duration = 0.1f } }
        });

        Animator.Play("idle");
    }

    public void Update(PlayerInput input, float deltaTime)
    {
        if (!IsAlive)
        {
            Animator.Update(deltaTime);
            return;
        }

        HandleMovement(input);
        UpdateState();
        Animator.Update(deltaTime);
    }

    public void Kill()
    {
        if (!IsAlive) return;
        IsAlive = false;
        Body.Velocity = Vector2.Zero;
        State = PlayerState.Dead;
        Animator.Play("dead");
    }

    private void HandleMovement(PlayerInput input)
    {
        float vx = 0;
        if (input.MoveLeft)  { vx = -MoveSpeed; FaceLeft = true; }
        if (input.MoveRight) { vx =  MoveSpeed; FaceLeft = false; }

        Body.Velocity = new Vector2(vx, Body.Velocity.Y);

        if (input.Jump && Body.IsGrounded)
            // COMPILE ERROR 3: ApplyImpulse expects 'Vec2' (broken PhysicsBody signature),
            // but we're passing a valid Vector2 — type mismatch cascades from Error 2.
            // Additionally, the argument is missing the Y component: new Vector2(JumpForce)
            // — Vector2 constructor requires two floats; one-argument form doesn't exist.
            Body.ApplyImpulse(new Vector2(JumpForce));
    }

    private void UpdateState()
    {
        float vy = Body.Velocity.Y;
        float vx = Body.Velocity.X;

        State = Body.IsGrounded
            ? (MathF.Abs(vx) > 1f ? PlayerState.Running : PlayerState.Idle)
            : (vy < 0 ? PlayerState.Jumping : PlayerState.Falling);

        string clip = State switch
        {
            PlayerState.Running => "run",
            PlayerState.Jumping => "jump",
            PlayerState.Falling => "fall",
            _                   => "idle",
        };

        Animator.Play(clip);
    }
}

public struct PlayerInput
{
    public bool MoveLeft;
    public bool MoveRight;
    public bool Jump;
}
