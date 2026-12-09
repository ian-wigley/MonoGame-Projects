using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Bird), "Bird")]
public class Bird : BaseEnemy
{
    public Bird() : base(0, 0, 0, null)
    {
        CurrentFrameX = 15;
        CurrentFrameY = 4;
        SheetSize = 4;
    }

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if (CurrentFrameX >= 14 + SheetSize) CurrentFrameX = 14;
        }
        
        WalkingEnemyUpdate((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}