using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

internal class Earth(Texture2D sprite)
{
    private const double ElapsedSecs = 0.1f;
    private const int EarthX = 600;
    private const int EarthY = 20;
    private const int SpriteHeight = 69;
    private const int SpriteWidth = 64;
    private const int SheetSize = 15;
    private const double MillisecondsPerFrame = 100;
    private double timeSinceLastFrame;
    private int earthFrame;
    
    private Rectangle EarthRect => new(earthFrame * SpriteWidth, /*10*/ 15 * SpriteHeight, SpriteWidth, SpriteHeight);

    public void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= MillisecondsPerFrame)
        {
            timeSinceLastFrame -= MillisecondsPerFrame;
            earthFrame = earthFrame % SheetSize + 1;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(sprite, new Vector2(EarthX, EarthY), EarthRect, Color.White);
    }
}