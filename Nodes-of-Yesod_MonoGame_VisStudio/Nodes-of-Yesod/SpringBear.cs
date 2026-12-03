using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

public class SpringBear : BaseEnemy
{
    public SpringBear(float xPos, float yPos, float speedX, float speedY, Texture2D sprite, List<Rectangle> platforms)
        : base(xPos, yPos, speedX, speedY, sprite)
    {
        this.platforms = platforms;
        frameSize = new Point(64, 69);
        CurrentFrameX = 4;
        CurrentFrameY = 4;
        SheetSize = 4;
        timeSinceLastFrame = 0;
        millisecondsPerFrame = 100;
    }
   
    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.Milliseconds;
        if (timeSinceLastFrame > millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if (CurrentFrameX == 9 && CurrentFrameY == 5)
            {
                CurrentFrameX = 6;
                CurrentFrameY = 4;
            }
            else if (CurrentFrameX >= SheetSize + 4)
            {
                CurrentFrameX = 4;
            }
        }

        CollisionCheck((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}