using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(ChasingEnemy), "ChasingEnemy")]
public class ChasingEnemy : BaseEnemy
{
    public ChasingEnemy() : base(0, 0, 0, null)
    {
    }

    public ChasingEnemy(float xPos, float yPos, float speedX, float speedY, Texture2D sprite, List<Rectangle> walls)
            : base(xPos, yPos, speedX, speedY, sprite)
    {
        CurrentFrameX = 4;
        CurrentFrameY = 5;
        SheetSize = 3;
        timeSinceLastFrame = 0;
        millisecondsPerFrame = 100;
    }

    public override void Update(GameTime gameTime)
    {
    }

    public new void Update(GameTime gameTime, Vector2 charliePos)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.Milliseconds;

        if (charliePos.X < position.X)
            position.X -= SpeedX;
        else if (charliePos.X > position.X) position.X += SpeedX;

        if (charliePos.Y < position.Y)
            position.Y -= SpeedY;
        else if (charliePos.Y > position.Y) position.Y += SpeedY;

        if (timeSinceLastFrame <= millisecondsPerFrame) return;
        timeSinceLastFrame -= millisecondsPerFrame;

        ++CurrentFrameX;
        if (CurrentFrameX >= 4 + SheetSize) CurrentFrameX = 4;
    }
}