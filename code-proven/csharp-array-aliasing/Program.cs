using System;

class Program {
    static void Main() {
        int[] original = { 1, 2, 3, 4, 5 };

        // 1. Assignment (alias)
        int[] alias = original;
        alias[0] = 99;
        Console.WriteLine($"original after alias: {string.Join(",", original)}");

        // Reset
        original[0] = 1;

        // 2. Clone (shallow copy)
        int[] copy = (int[])original.Clone();
        copy[0] = 88;
        Console.WriteLine($"original after copy: {string.Join(",", original)}");

        // 3. Span slice
        Span<int> slice = original.AsSpan()[1..4];
        slice[0] = 77;
        Console.WriteLine($"original after slice: {string.Join(",", original)}");
    }
}