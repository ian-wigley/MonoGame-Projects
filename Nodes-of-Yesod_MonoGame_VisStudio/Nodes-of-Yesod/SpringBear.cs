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
        CurrentFrameX = 0;
        CurrentFrameY = 20;
        SheetSize = 3;
    }
   
    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {            
            timeSinceLastFrame -= millisecondsPerFrame;
            CurrentFrameX = CurrentFrameX % SheetSize + 1;
        }
        CollisionCheck((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}