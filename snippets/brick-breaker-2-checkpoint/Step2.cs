    // The end of BrickBreakerGame.cs after step 2. See checkpoint.txt.
    // [snippet:Temporary]
    // ----- Temporary: later steps replace everything from here on. -----
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);             // the bars, if there are any
        _viewport.Reset();
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _viewport.GetScaleMatrix());
        _spriteBatch.FillRectangle(0, 0, ScreenWidth, ScreenHeight, Background);
        DrawWalls();
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
    // [/snippet:Temporary]
