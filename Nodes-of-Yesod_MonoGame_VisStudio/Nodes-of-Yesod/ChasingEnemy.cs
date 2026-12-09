using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(ChasingEnemy), "ChasingEnemy")]
public class ChasingEnemy : BaseEnemy
{
    public ChasingEnemy() : base(0, 0, 0, null)
    {
        CurrentFrameX = 4;
        CurrentFrameY = 5;
        SheetSize = 3;
    }

    public override void Update(GameTime gameTime)
    {
    }

    public void Update(GameTime gameTime, Vector2 charliePos)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if (CurrentFrameX >= 4 + SheetSize) CurrentFrameX = 4;
        }

        if (charliePos.X < position.X)
            position.X -= SpeedX;
        else if (charliePos.X > position.X) position.X += SpeedX;

        if (charliePos.Y < position.Y)
            position.Y -= SpeedY;
        else if (charliePos.Y > position.Y) position.Y += SpeedY;
    }
}