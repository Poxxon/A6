using OpenTK.Mathematics;

public class Camera
{
    public Vector3 Position = new Vector3(0, 0, 3);
    public float Pitch = 0f;   // up/down
    public float Yaw = -90f;   // left/right
    public float Speed = 2.5f;
    public float Sensitivity = 0.2f;
    public float Fov = 45f;

    public Vector3 Front => new Vector3(
        MathF.Cos(MathHelper.DegreesToRadians(Yaw)) * MathF.Cos(MathHelper.DegreesToRadians(Pitch)),
        MathF.Sin(MathHelper.DegreesToRadians(Pitch)),
        MathF.Sin(MathHelper.DegreesToRadians(Yaw)) * MathF.Cos(MathHelper.DegreesToRadians(Pitch))
    );

    public Matrix4 GetViewMatrix()
    {
        var front = Front.Normalized();
        return Matrix4.LookAt(Position, Position + front, Vector3.UnitY);
    }

    public void ProcessKeyboard(OpenTK.Windowing.GraphicsLibraryFramework.KeyboardState input, float deltaTime)
    {
        float velocity = Speed * deltaTime;
        Vector3 right = Vector3.Normalize(Vector3.Cross(Front, Vector3.UnitY));

        if (input.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.W))
            Position += Front * velocity;
        if (input.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.S))
            Position -= Front * velocity;
        if (input.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.A))
            Position -= right * velocity;
        if (input.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.D))
            Position += right * velocity;
    }

    public void ProcessMouse(float xOffset, float yOffset)
    {
        xOffset *= Sensitivity;
        yOffset *= Sensitivity;

        Yaw += xOffset;
        Pitch -= yOffset;
        Pitch = MathHelper.Clamp(Pitch, -89f, 89f);
    }

    public void ProcessScroll(float yOffset)
    {
        Fov = MathHelper.Clamp(Fov - yOffset, 1f, 90f);
    }
}