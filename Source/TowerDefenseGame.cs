using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoEngine;

namespace TowerDefenseGame;

public class TowerDefenseGame : Core
{
    private Texture2D truckKun;

    public TowerDefenseGame() : base("Tower Defense", 1280, 720, false)
    {
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        truckKun = Content.Load<Texture2D>("truck-kun");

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
        SpriteBatch.Draw(truckKun, Vector2.Zero, Color.White);
        SpriteBatch.End();

        base.Draw(gameTime);
    }
}
