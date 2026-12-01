#pragma warning disable CA1416

namespace System;

public class ConsoleDrawer
{
    readonly int width;
    readonly int height;

    readonly char[,] lastFrame;
    readonly char[,] currentFrame;

    public ConsoleDrawer(int width, int height)
    {
        this.width = width;
        this.height = height;

        lastFrame = new char[width, height];
        currentFrame = new char[width, height];

        foreach (var x in width)
        {
            foreach (var y in height)
            {
                lastFrame[x, y] = ' ';
                currentFrame[x, y] = ' ';
            }
        }

        Console.BufferWidth = Console.WindowWidth = Console.LargestWindowWidth;
        Console.BufferHeight = Console.WindowHeight = Console.LargestWindowHeight;
        Console.CursorVisible = false;
    }

    public void Put(int x, int y, char c)
    {
        currentFrame[x, y] = c;
    }

    public void Draw()
    {
        foreach (var x in width)
        {
            foreach (var y in height)
            {
                if (currentFrame[x, y] != lastFrame[x, y])
                {
                    Console.SetCursorPosition(x, y);
                    Console.Write(currentFrame[x, y]);

                    lastFrame[x, y] = currentFrame[x, y];
                }

                currentFrame[x, y] = ' ';
            }
        }
    }
}
