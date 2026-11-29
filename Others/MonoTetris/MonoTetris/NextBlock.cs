#region Using Statements

using Microsoft.Xna.Framework;
using MonoTetris.Graphics;
using MonoTetris.Helpers;

#endregion

namespace MonoTetris;

/// <summary>
///     This is a game component that implements IUpdateable.
/// </summary>
public class NextBlock : DrawableGameComponent
{
    #region Constants

    /// <summary>
    ///     Width and height of the preview grid
    /// </summary>
    private const int PreviewGridWidth = 5,
        PreviewGridHeight = 5;

    #endregion

    #region Constructor

    public NextBlock(TetrisGame setGame, Rectangle setNextBlockRect)
        : base(setGame)
    {
        game = setGame;
        nextBlockRect = setNextBlockRect;
    } // NextBlock(game)

    #endregion

    #region Draw

    public override void Draw(GameTime gameTime)
    {
        TextureFont.WriteText(nextBlockRect.X + 5, nextBlockRect.Y + 10, "Next:");

        var gridRect = new Rectangle(
            nextBlockRect.X + 5, nextBlockRect.Y + 43,
            nextBlockRect.Width - 15, nextBlockRect.Height - 46);
        var blockWidth = gridRect.Width / PreviewGridWidth;
        var blockHeight = gridRect.Height / PreviewGridHeight;

        for (var x = 0; x < PreviewGridWidth; x++)
        for (var y = 0; y < PreviewGridHeight; y++)
        {
            var blockData = TetrisGrid.BlockTypeShapesNormal[(int)nextBlockType];
            var isFilled = x > 0 && y > 0 &&
                           x - 1 < blockData.GetLength(0) &&
                           y - 1 < blockData.GetLength(1) &&
                           blockData[x - 1, y - 1] != 0;
            game.BlockSprite.Render(new Rectangle(
                    gridRect.X + x * blockWidth,
                    gridRect.Y + y * blockHeight,
                    blockWidth - 1, blockHeight - 1),
                TetrisGrid.BlockColor[isFilled ? (int)nextBlockType : 0]);
        } // for for
    } // Draw(gameTime)

    #endregion

    #region Variables

    /// <summary>
    ///     Remember game for accessing textures and sprites
    /// </summary>
    private readonly TetrisGame game;

    /// <summary>
    ///     Next block type we are currently displaying
    /// </summary>
    private TetrisGrid.BlockTypes nextBlockType = TetrisGrid.BlockTypes.Empty;

    /// <summary>
    ///     Set new random block and return the last block type.
    /// </summary>
    /// <returns></returns>
    public TetrisGrid.BlockTypes SetNewRandomBlock()
    {
        // Generate first next block if not done yet
        if (nextBlockType == TetrisGrid.BlockTypes.Empty)
            nextBlockType = (TetrisGrid.BlockTypes)
                (1 + RandomHelper.GetRandomInt(TetrisGrid.NumOfBlockTypes - 1));

        // Copy over current next and use it for current block
        var currentBlockType = nextBlockType;

        // Generate next random block type
        nextBlockType = (TetrisGrid.BlockTypes)
            (1 + RandomHelper.GetRandomInt(TetrisGrid.NumOfBlockTypes - 1));

        return currentBlockType;
    } // SetNewRandomBlock()

    /// <summary>
    ///     Rectangle for this element. Set in constructor, used in Draw.
    /// </summary>
    private readonly Rectangle nextBlockRect;

    #endregion
} // class NextBlock
// namespace XnaTetris