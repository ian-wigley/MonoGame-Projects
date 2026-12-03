using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Fish), "Fish")]
public class Fish : BaseEnemy
{
    public Fish() : base(0, 0, 0, null)
    {
    }

    public Fish(float xPos, float yPos, float speedX, float speedY, Texture2D sprite, List<Rectangle> walls)
        : base(xPos, yPos, speedX, speedY, sprite)
    {
        CurrentFrameX = 7;
        CurrentFrameY = 5;
        SheetSize = 6;
        timeSinceLastFrame = 0;
        millisecondsPerFrame = 100;
    }

    public Rectangle FishRect => new((int)position.X, (int)position.Y, 64, 69);
    
    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.Milliseconds;
        position.X += SpeedX;
        position.Y += SpeedY;

        if (timeSinceLastFrame > millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if (CurrentFrameX == 9 && CurrentFrameY == 5)
            {
                CurrentFrameX = 8;
                CurrentFrameY = 4;
            }
            else if (CurrentFrameX >= 8 + SheetSize)
            {
                CurrentFrameX = 8;
            }
        }

        if (position.Y is > 400 or < 0)
            SpeedY *= -1;

        foreach (var _ in platforms.Where(wallRects => FishRect.Intersects(wallRects)))
            if (SpeedX > 0)
            {
                position.X -= 5;
                SpeedX *= -1;
                facingLeft = true;
            }
            else
            {
                position.X += 5;
                SpeedX *= -1;
                facingLeft = false;
            }

        flip = facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
    }
}