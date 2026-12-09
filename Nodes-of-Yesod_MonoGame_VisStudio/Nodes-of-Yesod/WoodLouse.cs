using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(WoodLouse), "WoodLouse")]
public class WoodLouse : BaseEnemy
{
    public WoodLouse() : base(0, 0, 0, null)
    {
        CurrentFrameX = 0;
        CurrentFrameY = 5;
        SheetSize = 4;
    }

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;

            ++CurrentFrameX;
            if (CurrentFrameX >= CurrentFrameX + SheetSize) CurrentFrameX = 0;
        }

        WalkingEnemyUpdate((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}