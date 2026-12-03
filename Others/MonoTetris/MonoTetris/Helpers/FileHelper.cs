// Project: XnaTetris, File: FileHelper.cs
// Namespace: XnaTetris.Helpers, Class: FileHelper
// Path: C:\code\XnaTetris\Helpers, Author: Abi
// Code lines: 137, Size of file: 4,13 KB
// Creation date: 15.10.2006 09:08
// Last modified: 22.10.2006 18:03
// Generated with Commenter by abi.exDream.com

#region Using directives

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#endregion

namespace MonoTetris.Helpers;

/// <summary>
///     File helper class to get text lines, number of text lines, etc.
///     Update: Now also supports the XNA Storage classes :)
/// </summary>
public class FileHelper
{
    #region LoadGameContentFile

    /// <summary>
    ///     Load game content file, returns null if file was not found.
    /// </summary>
    /// <param name="relativeFilename">Relative filename</param>
    /// <returns>File stream</returns>
    public static FileStream LoadGameContentFile(string relativeFilename)
    {
        var fullPath = Path.Combine(
            AppContext.BaseDirectory, relativeFilename);
        if (!File.Exists(fullPath))
            return null;
        return File.Open(fullPath,
            FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
    } // LoadGameContentFile(relativeFilename)

    #endregion

    #region OpenOrCreateFileForCurrentPlayer

    /// <summary>
    ///     Open or create file for current player. Basically just creates a
    ///     FileStream using the specified FileMode flag, but on the Xbox360
    ///     we have to ask the user first where he wants to.
    ///     Basically used for the GameSettings and the Log class.
    /// </summary>
    /// <param name="filename">Filename</param>
    /// <param name="mode">Mode</param>
    /// <param name="access">Access</param>
    /// <returns>File stream</returns>
    public static FileStream OpenFileForCurrentPlayer(
        string filename, FileMode mode, FileAccess access)
    {
        var directory = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "XnaTetris");
        Directory.CreateDirectory(directory);
        var fullFilename = Path.Combine(directory, filename);

        // Opens or creates the requested file
        return new FileStream(
            fullFilename, mode, access, FileShare.ReadWrite);
    } // OpenFileForCurrentPlayer(filename, mode, access)

    #endregion

    #region Get text lines

    /// <summary>
    ///     Returns the number of text lines we got in a file.
    /// </summary>
    public static string[] GetLines(string filename)
    {
        try
        {
            var reader = new StreamReader(
                new FileStream(filename, FileMode.Open, FileAccess.Read),
                Encoding.UTF8);
            // Generic version
            var lines = new List<string>();
            do
            {
                lines.Add(reader.ReadLine());
            } while (reader.Peek() > -1);

            reader.Close();
            return [.. lines];
        } // try
        catch
        {
            // Failed to read, just return null!
            return null;
        } // catch
    } // GetLines(filename)

    #endregion

    #region Create text file

    /// <summary>
    ///     Create text file
    /// </summary>
    /// <param name="filename">Filename</param>
    /// <param name="textForFile">Text for file</param>
    /// <exception cref="IOException">
    ///     Will be thrown if file already exists.
    /// </exception>
    public static void CreateTextFile(
        string filename, string textForFile,
        Encoding fileEncoding)
    {
        var textWriter = new StreamWriter(
            new FileStream(filename, FileMode.Create, FileAccess.Write),
            fileEncoding); //System.Text.Encoding.UTF8);

        var textLines = StringHelper.SplitMultilineText(textForFile);
        foreach (var line in textLines)
            textWriter.WriteLine(line);
        textWriter.Close();
    } // CreateTextFile(filename, textForFile)

    #endregion
} // class FileHelper
// namespace XnaTetris.Helpers