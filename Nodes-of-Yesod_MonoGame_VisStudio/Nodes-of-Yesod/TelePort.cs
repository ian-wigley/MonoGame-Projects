using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(TelePort), "TelePort")]
public class TelePort() : BaseEnemy(0, 0, 0, null)
{
    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if (CurrentFrameX >= SheetSize) CurrentFrameX = 0;
        }
    }
}