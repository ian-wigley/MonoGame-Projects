using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(CockRoach), "CockRoach")]
public class CockRoach() : BaseEnemy(0, 0, 0, null, null)
{
    public override void Update(GameTime gameTime)
    {
    }
}