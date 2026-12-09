using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Caterpillar), "Caterpillar")]
public class Caterpillar : BaseEnemy
{
    public Caterpillar() : base(0, 0, 0, null)
    {
        CurrentFrameX = 0;
        CurrentFrameY = 7;
        SheetSize = 6;
    }

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if (CurrentFrameX >= SheetSize) CurrentFrameX = 0;
        }
        
        WalkingEnemyUpdate((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}