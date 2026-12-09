using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Fish), "Fish")]
public class Fish : BaseEnemy
{
    public Fish() : base(0, 0, 0, null)
    {
        CurrentFrameX = 7;
        CurrentFrameY = 5;
        SheetSize = 6;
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
                CurrentFrameX = 8;
                CurrentFrameY = 4;
            }
            else if (CurrentFrameX >= 8 + SheetSize)
            {
                CurrentFrameX = 8;
            }
        }

        WalkingEnemyUpdate((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}