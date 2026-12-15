using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(ChasingEnemy), "ChasingEnemy")]
public class ChasingEnemy : BaseEnemy
{
    public ChasingEnemy(float xPos, float yPos, float speedX, float speedY, Texture2D sprite, List<Rectangle> platforms) 
        : base(xPos, yPos, speedX, speedY, sprite)
    {
        CurrentFrameX = 0;
        CurrentFrameY = 11;
        SheetSize = 2;
    }

    public void Update(GameTime gameTime, Vector2 charliePos)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            CurrentFrameX = CurrentFrameX % SheetSize + 1;
        }

        if (charliePos.X < position.X)
            position.X -= SpeedX;
        else if (charliePos.X > position.X) position.X += SpeedX;

        if (charliePos.Y < position.Y)
            position.Y -= SpeedY;
        else if (charliePos.Y > position.Y) position.Y += SpeedY;
    }

    public override void Update(GameTime gameTime) {}
}