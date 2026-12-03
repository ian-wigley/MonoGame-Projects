using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(WoodLouse), "WoodLouse")]
public class WoodLouse : BaseEnemy
{
    public WoodLouse() : base(0, 0, 0, null)
    {
    }

    public WoodLouse(float xPos, float yPos, float speedX, Texture2D sprite)
        : base(xPos, yPos, speedX, sprite)
    {
        CurrentFrameX = 0;
        CurrentFrameY = 5;
        SheetSize = 4;
        timeSinceLastFrame = 0;
        millisecondsPerFrame = 100;
    }

    public Rectangle WoodLouseRect => new((int)position.X, (int)position.Y, 64, 69);
    
    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.Milliseconds;
        position.X += SpeedX;

        if (timeSinceLastFrame > millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;

            ++CurrentFrameX;
            if (CurrentFrameX >= CurrentFrameX + SheetSize) CurrentFrameX = 0;
        }

        foreach (var _ in platforms.Where(wallRects => WoodLouseRect.Intersects(wallRects)))
            if (speed > 0)
            {
                position.X -= 5;
                speed *= -1;
                facingLeft = true;
            }
            else
            {
                position.X += 5;
                speed *= -1;
                facingLeft = false;
            }

        flip = facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
    }
}