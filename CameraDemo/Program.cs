using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;

class Program : GameWindow
{
    private Camera _camera = new Camera();
    private Vector2 _lastMousePos;
    private bool _firstMove = true;
    private float _angle = 0f;

    private int _vao;
    private int _vbo;
    private int _shaderProgram;

    private readonly float[] _cubeVertices =
    {
        // Positions           // Colors
        -0.5f, -0.5f, -0.5f,   1f, 0f, 0f,
         0.5f, -0.5f, -0.5f,   0f, 1f, 0f,
         0.5f,  0.5f, -0.5f,   0f, 0f, 1f,
        -0.5f,  0.5f, -0.5f,   1f, 1f, 0f,
        -0.5f, -0.5f,  0.5f,   0f, 1f, 1f,
         0.5f, -0.5f,  0.5f,   1f, 0f, 1f,
         0.5f,  0.5f,  0.5f,   1f, 1f, 1f,
        -0.5f,  0.5f,  0.5f,   0f, 0f, 0f
    };

    private readonly uint[] _cubeIndices =
    {
        0,1,2,2,3,0,  // back
        4,5,6,6,7,4,  // front
        0,1,5,5,4,0,  // bottom
        2,3,7,7,6,2,  // top
        0,3,7,7,4,0,  // left
        1,2,6,6,5,1   // right
    };

    public Program() : base(GameWindowSettings.Default, new NativeWindowSettings()
    {
        ClientSize = new Vector2i(800, 600),
        Title = "OpenTK Modern Cube Demo"
    }) {}

    protected override void OnLoad()
    {
        GL.ClearColor(Color4.CornflowerBlue);
        GL.Enable(EnableCap.DepthTest);
        CursorState = CursorState.Grabbed;

        // Create VAO, VBO, EBO
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();
        int ebo = GL.GenBuffer();

        GL.BindVertexArray(_vao);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, _cubeVertices.Length * sizeof(float), _cubeVertices, BufferUsageHint.StaticDraw);

        GL.BindBuffer(BufferTarget.ElementArrayBuffer, ebo);
        GL.BufferData(BufferTarget.ElementArrayBuffer, _cubeIndices.Length * sizeof(uint), _cubeIndices, BufferUsageHint.StaticDraw);

        // Vertex positions
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);
        // Colors
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));
        GL.EnableVertexAttribArray(1);

        // Shaders
        string vertexShaderSrc = @"
            #version 330 core
            layout (location = 0) in vec3 aPos;
            layout (location = 1) in vec3 aColor;
            out vec3 ourColor;
            uniform mat4 model;
            uniform mat4 view;
            uniform mat4 projection;
            void main()
            {
                gl_Position = projection * view * model * vec4(aPos, 1.0);
                ourColor = aColor;
            }";

        string fragmentShaderSrc = @"
            #version 330 core
            in vec3 ourColor;
            out vec4 FragColor;
            void main()
            {
                FragColor = vec4(ourColor, 1.0);
            }";

        int vertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vertexShader, vertexShaderSrc);
        GL.CompileShader(vertexShader);
        GL.GetShader(vertexShader, ShaderParameter.CompileStatus, out int success);
        if (success == 0) throw new Exception(GL.GetShaderInfoLog(vertexShader));

        int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fragmentShader, fragmentShaderSrc);
        GL.CompileShader(fragmentShader);
        GL.GetShader(fragmentShader, ShaderParameter.CompileStatus, out success);
        if (success == 0) throw new Exception(GL.GetShaderInfoLog(fragmentShader));

        _shaderProgram = GL.CreateProgram();
        GL.AttachShader(_shaderProgram, vertexShader);
        GL.AttachShader(_shaderProgram, fragmentShader);
        GL.LinkProgram(_shaderProgram);
        GL.GetProgram(_shaderProgram, GetProgramParameterName.LinkStatus, out success);
        if (success == 0) throw new Exception(GL.GetProgramInfoLog(_shaderProgram));

        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        if (KeyboardState.IsKeyDown(Keys.Escape))
            Close();

        _camera.ProcessKeyboard(KeyboardState, (float)args.Time);

        var mouse = MouseState;
        if (_firstMove)
        {
            _lastMousePos = new Vector2(mouse.X, mouse.Y);
            _firstMove = false;
        }
        else
        {
            var deltaX = mouse.X - _lastMousePos.X;
            var deltaY = mouse.Y - _lastMousePos.Y;
            _lastMousePos = new Vector2(mouse.X, mouse.Y);
            _camera.ProcessMouse(deltaX, deltaY);
        }

        if (mouse.ScrollDelta.Y != 0)
            _camera.ProcessScroll(mouse.ScrollDelta.Y);

        _angle += (float)args.Time;
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.UseProgram(_shaderProgram);

        Matrix4 model = Matrix4.CreateRotationY(_angle);
        Matrix4 view = _camera.GetViewMatrix();
        Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(_camera.Fov), Size.X / (float)Size.Y, 0.1f, 100f);

        GL.UniformMatrix4(GL.GetUniformLocation(_shaderProgram, "model"), false, ref model);
        GL.UniformMatrix4(GL.GetUniformLocation(_shaderProgram, "view"), false, ref view);
        GL.UniformMatrix4(GL.GetUniformLocation(_shaderProgram, "projection"), false, ref projection);

        GL.BindVertexArray(_vao);
        GL.DrawElements(PrimitiveType.Triangles, _cubeIndices.Length, DrawElementsType.UnsignedInt, 0);

        SwapBuffers();
    }

    static void Main()
    {
        using (var game = new Program())
            game.Run();
    }
}