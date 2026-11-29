// Project: XnaTetris, File: Sound.cs
// Namespace: XnaTetris.Sounds, Class: Sound
// Path: C:\code\XnaTetris\Sounds, Author: Abi
// Code lines: 729, Size of file: 21,38 KB
// Creation date: 23.10.2006 17:21
// Last modified: 23.10.2006 23:28
// Generated with Commenter by abi.exDream.com

#region Using directives

#if DEBUG
//using NUnit.Framework;
#endif
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Input;
using MonoTetris.Game;
using MonoTetris.Graphics;
using MonoTetris.Helpers;

#endregion

namespace MonoTetris.Sounds;

/// <summary>
///     Sound
/// </summary>
internal class Sound
{
    #region Enums

    /// <summary>
    ///     Sounds we use in this game.
    /// </summary>
    /// <returns>Enum</returns>
    public enum Sounds
    {
        BlockMove,
        BlockRotate,
        BlockFalldown,
        LineKill,
        Fight,
        Victory,
        Lose
    } // enum Sounds

    #endregion

    #region Variables

    /// <summary>
    ///     Loaded sound effects by cue name.
    /// </summary>
    private static readonly Dictionary<string, SoundEffect> soundEffects = new();

    #endregion

    #region Update

    /// <summary>
    ///     Update (no longer needed for sound effects).
    /// </summary>
    public static void Update()
    {
    } // Update()

    #endregion

    #region Unit Testing

#if DEBUG
	/// <summary>
	///     Test play click sound
	/// </summary>
	//[Test]
    public static void TestPlayClickSound()
    {
        //int crazyCounter = 0;

        TestGame.Start(
            delegate
            {
                if (Input.MouseLeftButtonJustPressed ||
                    Input.GamePadAJustPressed)
                    Play(Sounds.BlockMove);
                else if (Input.MouseRightButtonJustPressed ||
                         Input.GamePadBJustPressed)
                    Play(Sounds.BlockRotate);
                else if (Input.KeyboardKeyJustPressed(Keys.D1))
                    Play(Sounds.BlockFalldown);
                else if (Input.KeyboardKeyJustPressed(Keys.D2))
                    Play(Sounds.LineKill);
                else if (Input.KeyboardKeyJustPressed(Keys.D3))
                    Play(Sounds.Fight);
                else if (Input.KeyboardKeyJustPressed(Keys.D4))
                    Play(Sounds.Victory);
                else if (Input.KeyboardKeyJustPressed(Keys.D5))
                    Play(Sounds.Lose);

                TextureFont.WriteText(2, 30,
                    "Press 0-5 or A/B or left/right mouse buttons to play back " +
                    "sounds!");
            });
    } // TestPlayClickSound()
#endif

    #endregion

    #region Constructor

    /// <summary>
    ///     Create sound
    /// </summary>
    static Sound()
    {
        LoadSound("BlockMove", "TetrisBlockMove.wav");
        LoadSound("BlockRotate", "TetrisRotate.wav");
        LoadSound("BlockFalldown", "TetrisBlockFalldown.wav");
        LoadSound("LineKill", "TetrisLineKill.wav");
        LoadSound("Fight", "TetrisFight.wav");
        LoadSound("Victory", "TetrisVictory.wav");
        LoadSound("Lose", "TetrisLose.wav");
    } // Sound()

    private static void LoadSound(string soundName, string fileName)
    {
        try
        {
            using (Stream stream = File.OpenRead(
                       Path.Combine(Directories.SoundsDirectory, fileName)))
            {
                soundEffects.Add(soundName, SoundEffect.FromStream(stream));
            }
        } // try
        catch (Exception ex)
        {
            Log.Write("Failed to load sound " + soundName + ": " + ex);
        } // catch
    } // LoadSound(soundName, fileName)

    #endregion

    #region Play

    /// <summary>
    ///     Play
    /// </summary>
    /// <param name="soundName">Sound name</param>
    public static void Play(string soundName)
    {
        try
        {
            SoundEffect effect;
            if (soundName != null && soundEffects.TryGetValue(soundName, out effect))
                effect.Play();
        } // try
        catch (Exception ex)
        {
            Log.Write("Playing sound " + soundName + " failed: " + ex);
        } // catch
    } // Play(soundName)

    /// <summary>
    ///     Play
    /// </summary>
    /// <param name="sound">Sound</param>
    public static void Play(Sounds sound)
    {
        Play(sound.ToString());
    } // Play(sound)

    #endregion
} // class Sound
// XnaTetris.Sounds