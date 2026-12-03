using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Fire), "Fire")]
public class Fire : BaseEnemy
{
    public Fire() : base(0, 0, 0, null)
    {
    }

    public Fire(float xPos, float yPos, float speedX, Texture2D sprite)
        : base(xPos, yPos, speedX, sprite)
    {
        CurrentFrameX = 10;
        CurrentFrameY = 5;
        SheetSize = 4;
        timeSinceLastFrame = 0;
        millisecondsPerFrame = 100;
        rect = new Rectangle((int)position.X, (int)position.Y, 64, 69);
    }

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.Milliseconds;
        position.X += speed;
        
        if (timeSinceLastFrame > millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;

            ++CurrentFrameX;
            if (CurrentFrameX >= 10 + SheetSize) CurrentFrameX = 10;
        }

        foreach (var _ in platforms.Where(wallRects => rect.Intersects(wallRects)))
            if (speed > 0)
            {
                position.X -= 5;
                speed *= -1;
            }
            else
            {
                position.X += 5;
                speed *= -1;
            }
    }
}