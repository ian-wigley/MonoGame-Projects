// Project: XnaTetris, File: TetrisGrid.cs
// Namespace: XnaTetris, Class: TetrisGrid
// Path: C:\code\XnaBook\XnaTetris, Author: Abi
// Code lines: 16, Size of file: 298 Bytes
// Creation date: 21.11.2006 03:56
// Last modified: 26.11.2006 13:21
// Generated with Commenter by abi.exDream.com

#region Using directives

using Microsoft.Xna.Framework;
using MonoTetris.Helpers;
using MonoTetris.Sounds;

#endregion

namespace MonoTetris;

/// <summary>
///     TetrisGrid helper class to manage the grid and all block types for
///     the tetris game.
/// </summary>
public class TetrisGrid : DrawableGameComponent
{
    #region Constructor

    public TetrisGrid(TetrisGame setGame, Rectangle setGridRect,
        Rectangle setNextBlockRect)
        : base(setGame)
    {
        game = setGame;
        gridRect = setGridRect;

        nextBlock = new NextBlock(game, setNextBlockRect);
        game.Components.Add(nextBlock);
    } // TetrisGrid(game)

    #endregion

    #region Initialize

    public override void Initialize()
    {
        // Precalculate Rotated shapes, for all types
        blockTypeShapes = new int[NumOfBlockTypes, 4][,];
        for (var type = 0; type < NumOfBlockTypes; type++)
        {
            var shape = BlockTypeShapesNormal[type];
            var width = shape.GetLength(0);
            var height = shape.GetLength(1);
            // Init all precalculated shapes
            blockTypeShapes[type, 0] = new int[height, width];
            blockTypeShapes[type, 1] = new int[width, height];
            blockTypeShapes[type, 2] = new int[height, width];
            blockTypeShapes[type, 3] = new int[width, height];
            for (var x = 0; x < width; x++)
            for (var y = 0; y < height; y++)
            {
                blockTypeShapes[type, 0][y, x] = shape[width - 1 - x, y];
                blockTypeShapes[type, 1][x, y] = shape[x, y];
                blockTypeShapes[type, 2][y, x] = shape[x, height - 1 - y];
                blockTypeShapes[type, 3][x, y] =
                    shape[width - 1 - x, height - 1 - y];
            } // for for
        } // for

        Restart();
        AddRandomBlock();

        base.Initialize();
    } // Initialize()

    #endregion

    #region Restart

    public void Restart()
    {
        for (var x = 0; x < GridWidth; x++)
        for (var y = 0; y < GridHeight; y++)
        {
            grid[x, y] = BlockTypes.Empty;
            floatingGrid[x, y] = false;
        } // for for

        //done automatically: AddRandomBlock();
        Sound.Play(Sound.Sounds.Fight);
    } // Restart()

    #endregion

    #region Add random block

    /// <summary>
    ///     Adds a random block in the top middle
    /// </summary>
    private void AddRandomBlock()
    {
        // Randomize block type and rotation
        currentBlockType = (int)nextBlock.SetNewRandomBlock();
        currentBlockRot = RandomHelper.GetRandomInt(4);

        // Get precalculated shape
        var shape = blockTypeShapes[currentBlockType, currentBlockRot];
        var xPos = GridWidth / 2 - shape.GetLength(0) / 2;
        // Center block at top most position of our grid
        currentBlockPos = new Point(xPos, 0);

        // Add new block
        for (var x = 0; x < shape.GetLength(0); x++)
        for (var y = 0; y < shape.GetLength(1); y++)
            if (shape[x, y] > 0)
            {
                // Check if there is already something
                if (grid[x + xPos, y] != BlockTypes.Empty)
                {
                    // Then game is over dude!
                    gameOver = true;
                    Sound.Play(Sound.Sounds.Lose);
                } // if
                else
                {
                    grid[x + xPos, y] = (BlockTypes)currentBlockType;
                    floatingGrid[x + xPos, y] = true;
                } // else
            } // for for if

        // Add 1 point per block!
        score++;
    } // AddRandomBlock()

    #endregion

    #region Rotate block

    public void RotateBlock()
    {
        // Clear old pos
        for (var x = 0; x < GridWidth; x++)
        for (var y = 0; y < GridHeight; y++)
            if (floatingGrid[x, y])
                grid[x, y] = BlockTypes.Empty;
        // Rotate and check if new position is valid
        var anythingBlocking = false;
        var newPos = new Point[4];
        var newPosNum = 0;

        var newRotation = (currentBlockRot + 1) % 4;
        var shape = blockTypeShapes[currentBlockType, newRotation];
        for (var x = 0; x < shape.GetLength(0); x++)
        for (var y = 0; y < shape.GetLength(1); y++)
            if (shape[x, y] > 0)
            {
                if (currentBlockPos.X + x >= GridWidth ||
                    currentBlockPos.Y + y >= GridHeight ||
                    currentBlockPos.X + x < 0 ||
                    currentBlockPos.Y + y < 0 ||
                    grid[currentBlockPos.X + x, currentBlockPos.Y + y] != BlockTypes.Empty)
                {
                    anythingBlocking = true;
                }
                else if (newPosNum < 4)
                {
                    newPos[newPosNum] = new Point(
                        currentBlockPos.X + x, currentBlockPos.Y + y);
                    newPosNum++;
                } // else if
            } // for for if

        // If anything is blocking restore old state
        if (anythingBlocking ||
            // Or we didn't get all 4 new positions?
            newPosNum != 4)
        {
            for (var x = 0; x < GridWidth; x++)
            for (var y = 0; y < GridHeight; y++)
                if (floatingGrid[x, y])
                    grid[x, y] = (BlockTypes)currentBlockType;
        } // if
        else
        {
            // Else we can rotate, lets do it!
            currentBlockRot = newRotation;
            for (var x = 0; x < GridWidth; x++)
            for (var y = 0; y < GridHeight; y++)
                floatingGrid[x, y] = false;
            for (var i = 0; i < 4; i++)
            {
                grid[newPos[i].X, newPos[i].Y] = (BlockTypes)currentBlockType;
                floatingGrid[newPos[i].X, newPos[i].Y] = true;
            } // for

            Sound.Play(Sound.Sounds.BlockRotate);
        } // else
    } // RotateBlock()

    #endregion

    #region Draw

    public override void Draw(GameTime gameTime)
    {
        // Show next block
        nextBlock.Draw(gameTime);

        // Calc sizes for block, etc.
        var blockWidth = gridRect.Width / GridWidth;
        var blockHeight = gridRect.Height / GridHeight;
        if (blockWidth < 2)
            blockWidth = 2;
        if (blockHeight < 2)
            blockHeight = 2;

        for (var x = 0; x < GridWidth; x++)
        for (var y = 0; y < GridHeight; y++)
            game.BlockSprite.Render(new Rectangle(
                    gridRect.X + x * blockWidth,
                    gridRect.Y + y * blockHeight,
                    blockWidth - 1, blockHeight - 1),
                BlockColor[(int)grid[x, y]]); // for for
    } // Draw(gameTime)

    #endregion

    #region Constants

    private const int GridWidth = 12;
    private const int GridHeight = 20;

    /// <summary>
    ///     Block types we can have for each new block that falls down.
    /// </summary>
    public enum BlockTypes
    {
        Empty,
        Block,
        Triangle,
        Line,
        RightT,
        LeftT,
        RightShape,
        LeftShape
    } // enum BlockTypes

    /// <summary>
    ///     Number of block types we can use for each grid block.
    /// </summary>
    public static readonly int NumOfBlockTypes =
// #if XBOX360
// 			8;
// #else
        EnumHelper.GetSize(typeof(BlockTypes));
// #endif

	/// <summary>
	///     Block colors for each block type.
	/// </summary>
	public static readonly Color[] BlockColor =
    [
        new(60, 60, 60, 128), // Empty, color unused
        new(50, 50, 255, 255), // Line, blue
        new(160, 160, 160, 255), // Block, gray
        new(255, 50, 50, 255), // RightT, red
        new(255, 255, 50, 255), // LeftT, yellow
        new(50, 255, 255, 255), // RightShape, teal
        new(255, 50, 255, 255), // LeftShape, purple
        new(50, 255, 50, 255) // Triangle, green
    ]; // Color[] BlockColor

	/// <summary>
	///     Unrotated shapes
	/// </summary>
	public static readonly int[][,] BlockTypeShapesNormal =
    [
        // Empty
        new[,] { { 0 } },
        // Line
        new[,] { { 0, 1, 0 }, { 0, 1, 0 }, { 0, 1, 0 }, { 0, 1, 0 } },
        // Block
        new[,] { { 1, 1 }, { 1, 1 } },
        // RightT
        new[,] { { 1, 1 }, { 1, 0 }, { 1, 0 } },
        // LeftT
        new[,] { { 1, 1 }, { 0, 1 }, { 0, 1 } },
        // RightShape
        new[,] { { 0, 1, 1 }, { 1, 1, 0 } },
        // LeftShape
        new[,] { { 1, 1, 0 }, { 0, 1, 1 } },
        // LeftShape
        new[,] { { 0, 1, 0 }, { 1, 1, 1 }, { 0, 0, 0 } }
    ]; // BlockTypeShapesNormal

    #endregion

    #region Variables

    /// <summary>
    ///     Remember game for accessing textures and sprites
    /// </summary>
    private readonly TetrisGame game;

    /// <summary>
    ///     Precalculated Rotated shapes
    /// </summary>
    private static int[,][,] blockTypeShapes;

    /// <summary>
    ///     The actual grid, contains all blocks,
    ///     including the currently falling block.
    /// </summary>
    private readonly BlockTypes[,] grid = new BlockTypes[GridWidth, GridHeight];

    /// <summary>
    ///     Use this simple array to see where the floating parts are.
    ///     Simply check from bottom up and putting stuff in the next line.
    /// </summary>
    private readonly bool[,] floatingGrid = new bool[GridWidth, GridHeight];

    /// <summary>
    ///     When game is over, this is set to true, start over then!
    /// </summary>
    public bool gameOver;

    /// <summary>
    ///     Remember current block type and rotation
    /// </summary>
    private int currentBlockType;

    private int currentBlockRot;
    private Point currentBlockPos;

    /// <summary>
    ///     Next block game component, does not only store the next block type,
    ///     but also displays it.
    /// </summary>
    internal NextBlock nextBlock;

    /// <summary>
    ///     Grid rectangle for drawing.
    /// </summary>
    private readonly Rectangle gridRect;

    #endregion

    #region Move block

    public enum MoveTypes
    {
        Left,
        Right,
        Down
    } // enum MoveTypes

    /// <summary>
    ///     Remember if moving down was blocked, this increases
    ///     the game speed because we can force the next block!
    /// </summary>
    public bool movingDownWasBlocked;

    /// <summary>
    ///     Move current floating block to left, right or down.
    ///     If anything is blocking, moving is not possible and
    ///     nothing gets changed!
    /// </summary>
    /// <returns>Returns true if moving was successful, otherwise false</returns>
    public bool MoveBlock(MoveTypes moveType)
    {
        // Clear old pos
        for (var x = 0; x < GridWidth; x++)
        for (var y = 0; y < GridHeight; y++)
            if (floatingGrid[x, y])
                grid[x, y] = BlockTypes.Empty;
        // Move stuff to new position
        var anythingBlocking = false;
        var newPos = new Point[4];
        var newPosNum = 0;
        if (moveType == MoveTypes.Left)
        {
            for (var x = 0; x < GridWidth; x++)
            for (var y = 0; y < GridHeight; y++)
                if (floatingGrid[x, y])
                {
                    if (x - 1 < 0 ||
                        grid[x - 1, y] != BlockTypes.Empty)
                    {
                        anythingBlocking = true;
                    }
                    else if (newPosNum < 4)
                    {
                        newPos[newPosNum] = new Point(x - 1, y);
                        newPosNum++;
                    } // else if
                } // for for if
        } // if (left)
        else if (moveType == MoveTypes.Right)
        {
            for (var x = 0; x < GridWidth; x++)
            for (var y = 0; y < GridHeight; y++)
                if (floatingGrid[x, y])
                {
                    if (x + 1 >= GridWidth ||
                        grid[x + 1, y] != BlockTypes.Empty)
                    {
                        anythingBlocking = true;
                    }
                    else if (newPosNum < 4)
                    {
                        newPos[newPosNum] = new Point(x + 1, y);
                        newPosNum++;
                    } // else if
                } // for for if
        } // if (right)
        else if (moveType == MoveTypes.Down)
        {
            for (var x = 0; x < GridWidth; x++)
            for (var y = 0; y < GridHeight; y++)
                if (floatingGrid[x, y])
                {
                    if (y + 1 >= GridHeight ||
                        grid[x, y + 1] != BlockTypes.Empty)
                    {
                        anythingBlocking = true;
                    }
                    else if (newPosNum < 4)
                    {
                        newPos[newPosNum] = new Point(x, y + 1);
                        newPosNum++;
                    } // else if
                } // for for if

            if (anythingBlocking)
                movingDownWasBlocked = true;
        } // if (down)

        // If anything is blocking restore old state
        if (anythingBlocking ||
            // Or we didn't get all 4 new positions?
            newPosNum != 4)
        {
            for (var x = 0; x < GridWidth; x++)
            for (var y = 0; y < GridHeight; y++)
                if (floatingGrid[x, y])
                    grid[x, y] = (BlockTypes)currentBlockType;
            return false;
        } // if

        if (moveType == MoveTypes.Left)
            currentBlockPos = new Point(currentBlockPos.X - 1, currentBlockPos.Y);
        else if (moveType == MoveTypes.Right)
            currentBlockPos = new Point(currentBlockPos.X + 1, currentBlockPos.Y);
        else if (moveType == MoveTypes.Down)
            currentBlockPos = new Point(currentBlockPos.X, currentBlockPos.Y + 1);

        // Else we can move to the new position, lets do it!
        for (var x = 0; x < GridWidth; x++)
        for (var y = 0; y < GridHeight; y++)
            floatingGrid[x, y] = false;
        for (var i = 0; i < 4; i++)
        {
            grid[newPos[i].X, newPos[i].Y] = (BlockTypes)currentBlockType;
            floatingGrid[newPos[i].X, newPos[i].Y] = true;
        } // for

        Sound.Play(Sound.Sounds.BlockMove);

        return true;
        // else
    } // MoveBlock(moveType)

    #endregion

    #region Update

    // Current score we got
    public int score;

    // Number of lines we crushed
    public int lines;

    /// <summary>
    ///     Update whole field, move current floating stuff down
    ///     and check if any full lines are given.
    ///     Note: Do not use the override Update(gameTime) method here,
    ///     Update is ONLY called when 1000ms have passed (level 1), or
    ///     100ms for level 10.
    /// </summary>
    public void Update()
    {
        if (gameOver)
            return;

        // Try to move floating stuff down
        if (!MoveBlock(MoveTypes.Down) ||
            movingDownWasBlocked)
        {
            // Failed? Then fix floating stuff, not longer moveable!
            for (var x = 0; x < GridWidth; x++)
            for (var y = 0; y < GridHeight; y++)
                floatingGrid[x, y] = false;
            Sound.Play(Sound.Sounds.BlockFalldown);
        } // if

        movingDownWasBlocked = false;

        // Check if we got any moveable stuff,
        // if not add new random block at top!
        var canMove = false;
        for (var x = 0; x < GridWidth; x++)
        for (var y = 0; y < GridHeight; y++)
            if (floatingGrid[x, y])
                canMove = true;
        if (!canMove)
        {
            var linesKilled = 0;
            // Check if we got a full line
            for (var y = 0; y < GridHeight; y++)
            {
                var fullLine = true;
                for (var x = 0; x < GridWidth; x++)
                    if (grid[x, y] == BlockTypes.Empty)
                    {
                        fullLine = false;
                        break;
                    } // for if

                // We got a full line?
                if (fullLine)
                {
                    // Move everything down
                    for (var yDown = y - 1; yDown > 0; yDown--)
                    for (var x = 0; x < GridWidth; x++)
                        grid[x, yDown + 1] = grid[x, yDown];
                    // Clear top line
                    for (var x = 0; x < GridWidth; x++)
                        grid[0, x] = BlockTypes.Empty;
                    // Add 10 points and count line
                    score += 10;
                    lines++;
                    linesKilled++;
                    Sound.Play(Sound.Sounds.LineKill);
                } // if
            } // for

            // If we killed 2 or more lines, add extra score
            if (linesKilled >= 2)
                score += 5;
            if (linesKilled >= 3)
                score += 10;
            if (linesKilled >= 4)
                score += 25;

            // Add new block at top
            AddRandomBlock();
        } // if
    } // Update()

    #endregion
} // class TetrisGrid
// namespace XnaTetris.TetrisGrid