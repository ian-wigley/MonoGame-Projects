using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

public class BlueThingy : BaseEnemy
{
    public BlueThingy(float xPos, float yPos, float speedX, float speedY, Texture2D sprite, List<Rectangle> platforms)
        : base(xPos, yPos, speedX, speedY, sprite)
    {
        this.platforms = platforms;
        CurrentFrameX = 7;
        CurrentFrameY = 5;
        SheetSize = 7;
        timeSinceLastFrame = 0;
    }
    
    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if (CurrentFrameX == 9 && CurrentFrameY == 5)
            {
                CurrentFrameX = 12;
                CurrentFrameY = 3;
            }
            else if (CurrentFrameX >= SheetSize + 12)
            {
                CurrentFrameX = 12;
            }
        }

        CollisionCheck((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}