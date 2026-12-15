using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

internal class Rocket(Texture2D sprite)
{
    private const int Frame = 17;
    private const int SpriteHeight = 69;
    private const int SpriteWidth = 64;
    private const float Speed = 100;
    private Vector2 position = new(0, 100.0f);

    private Rectangle Rect => new(Frame * SpriteWidth, 12 * SpriteHeight, SpriteWidth, SpriteHeight);

    public int RocketScreen { get; private set; }

    public void Update(GameTime gameTime)
    {
        var dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        position += new Vector2(Speed * dt, 0);
        
        if (position.X is >= 0 and <= 800) position.X += 1;
        if (position.X >= 801)
        {
            position.X = 0;
            RocketScreen += 1;
        }
        if (RocketScreen > 15) RocketScreen = 0;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(sprite, position, Rect, Color.White);
    }
}