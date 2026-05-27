# Self-Assessment — 2D Physics Platformer Engine (Broken Build)

## Architectural Decisions

The architecture follows the same four-layer split as my earlier draft: Physics, Level, Entities, and Animation, with the physics engine at the bottom and no upward dependencies. The fixed-timestep accumulator design is sound in principle — I kept it because deterministic simulation is critical for testability.

I separated `LevelData` (the data model) from `LevelLoader` (the parser and collider builder) so the loader is usable without a running physics world. The intention was for `BuildColliders` to return a list of bodies so callers can track them; at some point during refactoring I changed the return type in the signature but forgot to update the body, leaving a type mismatch I did not catch before submission.

The `PlayerInput` struct decoupling is something I'm confident in — it allows the test harness to drive the player without any windowing dependency.

---

## Tradeoffs Considered

AABB with MTV was chosen over SAT for the same reasons as before: all geometry is axis-aligned, and AABB is simpler to implement correctly. I still believe this is the right choice.

I chose to make `Step()` return `bool` during a refactor where I was experimenting with returning a "simulation still active" flag. I never finished that change — `Update()` still calls `Step()` as if it returns void, and `Step()` itself has no return statement, so the code does not compile. The correct fix is either to revert `Step()` to `void` or add a return value and update all call sites.

---

## What I Would Change

**The `Vec2` type error in `PhysicsBody.ApplyImpulse`** is a rename artifact. I was exploring whether to rename the type for clarity but only changed the method signature, not the type definition. `Vec2` does not exist; it should be `Vector2`. This cascades into `Player.HandleMovement` where `ApplyImpulse` is called.

**The `Vector2` constructor call in `Player.HandleMovement`** passes only one argument (`JumpForce`) to a constructor that requires two floats (`x` and `y`). The intent was `new Vector2(0, JumpForce)`. This is a straightforward typo introduced when I extracted the jump force into a field.

**The `BuildColliders` return type** is declared as `LevelData` but the method builds and returns a `List<PhysicsBody>`. This is a copy-paste error from when I duplicated the method signature from a different overload. The return type should be `List<Physics.PhysicsBody>`.

**The `Step()` missing return** — the method is declared `bool Step(float dt)` but has no `return` statement. Combined with `Update()` calling it as if it were `void`, this produces two errors. Reverting to `void` is the simplest fix.

If I had run `dotnet build` before submitting these four errors would all have appeared as compiler diagnostics. I should have built before submission.

---

## Security Considerations

- No unsafe blocks, no P/Invoke, no network calls — the attack surface is the level file parser, which reads plain text with no expression evaluation.
- The `LoadFromFile` path should be validated against a trusted directory in production.
- None of the compile errors introduce security issues; they are all type-system mistakes rather than logic errors in security-relevant code paths.
- Because the project does not compile, no code actually executes, so there is no runtime risk from this build.
