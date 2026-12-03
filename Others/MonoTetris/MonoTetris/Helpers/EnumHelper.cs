// Project: XnaTetris, File: EnumHelper.cs
// Namespace: XnaTetris.Helpers, Class: EnumHelper
// Path: C:\code\XnaTetris\Helpers, Author: Abi
// Code lines: 11, Size of file: 161 Bytes
// Creation date: 24.11.2005 12:46
// Last modified: 02.12.2005 19:33
// Generated with Commenter by abi.exDream.com

#region Using directives

using System;
using System.Collections;

#endregion

namespace MonoTetris.Helpers;
// #if !XBOX360
/// <summary>
///     Enum helper
/// </summary>
internal class EnumHelper
{
    #region Get size

    /// <summary>
    ///     Get number of elements of a enum (accessing enum by type)
    /// </summary>
    public static int GetSize(Type enumType)
    {
        return Enum.GetNames(enumType).Length;
    } // GetSize(enumType)

    #endregion

    #region Get enumerator

    /// <summary>
    ///     Get enumerator
    /// </summary>
    private static EnumEnumerator GetEnumerator(Type enumType)
    {
        return new EnumEnumerator(enumType);
    } // GetEnumerator(enumType)

    #endregion

    #region Search enumerator

    /// <summary>
    ///     Search enumerator
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="name">Name</param>
    /// <returns>Object</returns>
    public static object SearchEnumerator(Type type, string name)
    {
        foreach (var objEnum in GetEnumerator(type))
            if (StringHelper.Compare(objEnum.ToString(), name))
                return objEnum;

        // Else not found, just return first!
        return 0;
    } // SearchEnumerator(type, name)

    #endregion

    #region Get all enum names

    /// <summary>
    ///     Get all names from an enum.
    ///     E.g. If we have an enum with 3 values (A, B and C),
    ///     then return "A, B, C".
    /// </summary>
    /// <param name="type">
    ///     Enum type, will be passed to
    ///     GetEnumerator
    /// </param>
    /// <returns>String with all enum names</returns>
    public static string GetAllEnumNames(Type type)
    {
        // Simplified version
        return StringHelper.WriteArrayData(GetEnumerator(type));

        /*same code, but more complicated:
        List<string> returnList = new List<string>();
        foreach (Enum enumValue in GetEnumerator(type))
            returnList.Add(enumValue.ToString());
        return StringHelper.WriteArrayData(returnList);
         */
    } // GetAllEnumNames(type)

    #endregion

    #region Enum enumerator class

    /// <summary>
    ///     Enum enumerator helper for GetEnumerator,
    ///     this allows us to enumerate enums just like collections.
    /// </summary>
    private class EnumEnumerator : IEnumerator, IEnumerable
    {
	    /// <summary>
	    ///     Length of enum
	    /// </summary>
	    private readonly int enumLength;

	    /// <summary>
	    ///     The enum we use
	    /// </summary>
	    private readonly Type enumType;

	    /// <summary>
	    ///     Own index
	    /// </summary>
	    private int index;

	    /// <summary>
	    ///     Create enum enumerator
	    /// </summary>
	    public EnumEnumerator(Type setEnumType)
        {
            enumType = setEnumType;
            index = -1;
            enumLength = GetSize(enumType);
        } // EnumEnumerator(setEnumType)

	    /// <summary>
	    ///     Get enumerator
	    /// </summary>
	    public IEnumerator GetEnumerator()
        {
            return this;
        } // GetEnumerator()

	    /// <summary>
	    ///     Own
	    /// </summary>
	    public object Current
        {
            get
            {
                if (index >= 0 &&
                    index < enumLength)
                    return Enum.GetValues(enumType).GetValue([index]);
                // Just return first entry if index is invalid
                return Enum.GetValues(enumType).GetValue([0]);
            } // get
        } // Current

	    /// <summary>
	    ///     Move next
	    /// </summary>
	    public bool MoveNext()
        {
            index++;

            // Finished?
            return index < enumLength;
        } // MoveNext()

	    /// <summary>
	    ///     Reset
	    /// </summary>
	    public void Reset()
        {
            index = -1;
        } // Reset()
    } // class EnumEnumerator

    #endregion

    #region Unit Testing

#if DEBUG
    /*include NUnit.Framework for this
    /// <summary>
    /// EnumHelper tests to find out if all methods work properly.
    /// </summary>
    [TestFixture]
    public class EnumHelperTests
    {
        /// <summary>
        /// Test GetAllEnumNames method, which does return all names
        /// from the enum. We test the RocketCommanderForm MenuButtons.
        /// </summary>
        [Test]
        public void TestGetAllEnumNames()
        {
            Assert.AreEqual(
                "Missions, Highscore, Credits, Help, Options, Exit, Back",
                EnumHelper.GetAllEnumNames(typeof(MenuButton)));
        } // TestGetAllEnumNames()
    } // class EnumHelperTests
     */
#endif

    #endregion
} // class EnumHelper
// #endif
// namespace XnaTetris.Helpers