/*
 * File Name: Program8257.cs
 * Project: dotNet5786_minip
 * Description: Contains the user greeting workflow for the console application.
 * Author: Yossi Yossi
 * Creation Date: 03/11/2025
 */

using System;

/// <summary>
/// Coordinates supplementary welcome interactions for the application.
/// </summary>
/// <remarks>
/// Responsible for collecting user details and delivering personalized output.
/// </remarks>
partial class Program
{
    /// <summary>
    /// Requests the user's name and displays a greeting.
    /// </summary>
    /// <returns>Nothing. This method writes results directly to the console.</returns>
    static void Welcome8257()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();  // read user's input
        Console.WriteLine("{0}, welcome to my first console application", name);
    }
}
