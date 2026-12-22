    // The end of BrickBreakerGame.cs after step 5. See checkpoint.txt.
    // [snippet:Temporary]
    // ----- Temporary: step 6 replaces everything from here on. -----
    private Paddle _paddle;
    private Ball _ball;
    private Texture2D _brickTexture;
    private List<Brick> _bricks;

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _paddle = new Paddle(Content.Load<Texture2D>("Sprites/paddle"));
        _paddle.Position = new Vector2(ScreenWidth / 2f, PaddleY);
        _ball = new Ball(Content.Load<Texture2D>("Sprites/ball"));
        _brickTexture = Content.Load<Texture2D>("Sprites/brick");
        var brickSize = new Vector2(_brickTexture.Width, _brickTexture.Height) * Scale;
        _bricks = Levels.Build(0, brickSize);
    }

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);             // before reading any input
        _viewport.Reset();
        float dt = gameTime.GetElapsedSeconds();
        _paddle.Update(dt, _viewport.PointToScreen(InputHelper.NewMouse.Position).X);
        MoveBall(dt);
        if (KeyboardCondition.Pressed(Keys.Escape))
            Exit();
        InputHelper.UpdateCleanup();                   // after reading all input
        base.Update(gameTime);
    }

    private void MoveBall(float dt)
    {
        if (_ball.OnPaddle)
        {
            // Ride on the paddle until launched.
            _ball.Position = _paddle.Position - new Vector2(0f, _ball.Radius);
            if (Controls.Start.Pressed())
                _ball.Launch();
            return;
        }

        _ball.Position += _ball.Velocity * dt;
        foreach (BoundingBox2D wall in Walls)
            Bounce(wall);
        Bounce(_paddle.Bounds);
        for (int i = _bricks.Count - 1; i >= 0; i--)
        {
            if (Bounce(_bricks[i].Bounds))
                _bricks.RemoveAt(i);
        }
        if (_ball.Position.Y > ScreenHeight)
            _ball.OnPaddle = true;                     // missed: try again
    }

    /// <summary>Bounces the ball off a box. False if it doesn't touch it.</summary>
    private bool Bounce(BoundingBox2D box)
    {
        if (!_ball.Shape.TryGetCollision(box, out CollisionResult2D hit))
            return false;
        _ball.BounceOff(hit);
        return true;
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);             // the bars, if there are any
        _viewport.Reset();
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _viewport.GetScaleMatrix());
        _spriteBatch.FillRectangle(0, 0, ScreenWidth, ScreenHeight, Background);
        foreach (Brick brick in _bricks)
            brick.Draw(_spriteBatch, _brickTexture);
        DrawWalls();
        _paddle.Draw(_spriteBatch);
        _ball.Draw(_spriteBatch);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
    // [/snippet:Temporary]
