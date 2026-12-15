using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(TelePort), "TelePort")]
public class TelePort : BaseEnemy
{
    public TelePort() : base(0, 0, 0, null) {
        CurrentFrameX = 0;
        CurrentFrameY = 24;
        SheetSize = 2;
    }


    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            CurrentFrameX = CurrentFrameX % SheetSize + 1;
            // ++CurrentFrameX;
            // if (CurrentFrameX >= SheetSize) CurrentFrameX = 0;
        }
    }
}