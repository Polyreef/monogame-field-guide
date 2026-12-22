    // The end of BrickBreakerGame.cs after step 3. See checkpoint.txt.
    // [snippet:Temporary]
    // ----- Temporary: later steps replace everything from here on. -----
    private Paddle _paddle;

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _paddle = new Paddle(Content.Load<Texture2D>("Sprites/paddle"));
        _paddle.Position = new Vector2(ScreenWidth / 2f, PaddleY);
    }

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);             // before reading any input
        _viewport.Reset();
        float dt = gameTime.GetElapsedSeconds();
        _paddle.Update(dt, _viewport.PointToScreen(InputHelper.NewMouse.Position).X);
        if (KeyboardCondition.Pressed(Keys.Escape))
            Exit();
        InputHelper.UpdateCleanup();                   // after reading all input
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);             // the bars, if there are any
        _viewport.Reset();
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _viewport.GetScaleMatrix());
        _spriteBatch.FillRectangle(0, 0, ScreenWidth, ScreenHeight, Background);
        DrawWalls();
        _paddle.Draw(_spriteBatch);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
    // [/snippet:Temporary]
