using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoEngine;
using MonoEngine.Rendering;
using TowerDefenseGame.Constants;

namespace TowerDefenseGame;

public class TowerDefenseGame : Core
{
    public TowerDefenseGame() : base("Tower Defense", 1280, 720, false)
    {
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        TextureCache.LoadContent([Textures.TRUCK_KUN]);

        base.LoadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || 
            Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        
        SpriteBatch.Begin();
        SpriteBatch.Draw(TextureCache.Load(Textures.TRUCK_KUN), Vector2.Zero, Color.White);
        SpriteBatch.End();

        base.Draw(gameTime);
    }
}
