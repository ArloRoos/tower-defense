using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoEngine;
using MonoEngine.Common;
using MonoEngine.Rendering;
using MonoEngine.Input;
using TowerDefenseGame.Constants;

namespace TowerDefenseGame;

public class TowerDefenseGame : Core
{
    private float scale = 1.0f;

    public TowerDefenseGame() : base("Tower Defense", 1280, 720, false)
    {
    }

    protected override void Initialize()
    {
        Logger.Level = Logger.LogLevel.Trace;
        Logger.PostInfo("Initializing...");

        base.Initialize();
    }

    protected override void LoadContent()
    {   
        Logger.PostInfo("Loading content...");

        TextureCache.SetDefaultTexture(Textures.MISSING);

        base.LoadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || 
            Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        Inputs.Update();

        this.scale = 1.0f + (Inputs.Mouse.ScrollWheel * 0.0005f);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        
        IRenderingProfile profile = IRenderingProfile.Builder
            .Texture(TextureCache.Load(Textures.TRUCK_KUN))
            .Position(new Vector2(750f, 200f))
            .Scale(this.scale)
            .Build();

        Rendering.Begin();
        Rendering.Draw(profile);
        Rendering.End();

        base.Draw(gameTime);
    }
}
