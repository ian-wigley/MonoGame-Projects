using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Alf), "Alf")]
public class Alf : BaseEnemy
{
    private bool turning = false;

    public Alf() : base(0, 0, 0, null)
    {
        CurrentFrameX = 0;
        CurrentFrameY = 3;
        SheetSize = 8;
    }

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if ((CurrentFrameX >= SheetSize && !turning) || (turning && CurrentFrameX >= SheetSize + 3))
                CurrentFrameX = 0;
        }

        WalkingEnemyUpdate((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}