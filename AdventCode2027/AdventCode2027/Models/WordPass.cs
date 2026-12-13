namespace AdventCode2027.Models;

public class WordPass
{
    public WordPass()
    {
    }

    /// <summary>
    /// My solution which works for part 1 but .NET doesn't support strings longer than 2GB so it fails for part 2.
    /// Even if it could it would probably take forever.
    /// </summary>
    /// <param name="seed"></param>
    /// <param name="passwordStart"></param>
    /// <param name="passwordLength"></param>
    /// <returns></returns>
    public string GeneratePassword(string seed, int passwordStart, int passwordLength)
    {
        int iter = 1;
        string passBlock = seed;

        do
        {
            var temp = passBlock.Substring(iter - 1, iter).ToCharArray().Reverse();
            passBlock = passBlock + string.Join("", temp);
            iter++;
        } while (passBlock.Length <= passwordStart + passwordLength);
        return passBlock.Substring(passwordStart - 1, passwordLength);
    }

    /// <summary>
    /// Codex solution which works for part 2.  It calculates the character at a given index without generating the entire string.
    /// Works part 1 and part 2.
    /// Prompt: Can this c# method be rewritten as a Linq expression so that one does not need to allocate a string or character array of super size?
    /// gave the method above and the test seed. Got a solution for ints.
    /// Then added this prompt: Would please alter this to accommodate long integers with the passwordStart at being more than 100000000000000?
    /// These 4 methods blow were generated.
    /// </summary>
    /// <param name="seed"></param>
    /// <param name="passwordStart"></param>
    /// <param name="passwordLength"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public string GeneratePassword(string seed, long passwordStart, int passwordLength)
    {
        if (passwordStart < 1)
            throw new ArgumentOutOfRangeException(nameof(passwordStart));

        long firstIndex = passwordStart - 1;

        if (passwordLength > 0 &&
            firstIndex > long.MaxValue - ((long)passwordLength - 1))
        {
            throw new ArgumentOutOfRangeException(nameof(passwordStart));
        }

        return string.Create(
            passwordLength,
            (Seed: seed, FirstIndex: firstIndex),
             (destination, state) =>
            {
                for (int i = 0; i < destination.Length; i++)
                    destination[i] = CharAt(state.Seed, state.FirstIndex + i);
            });
    }

    private char CharAt(string seed, long index)
    {
        while (index >= seed.Length)
        {
            long offset = index - seed.Length;
            long round = FindRound(offset);

            long blockStart = seed.Length + ((round - 1) * round / 2);

            // Map this character back into the previous round.
            index = 2 * round - 2 - (index - blockStart);
        }

        return seed[(int)index];
    }

    private long FindRound(long offset)
    {
        long low = 1, high = 1;

        while (!TriangularGreaterThan(high, offset))
            high *= 2;

        while (low < high)
        {
            long middle = low + (high - low) / 2;

            if (TriangularGreaterThan(middle, offset))
                high = middle;
            else
                low = middle + 1;
        }

        return low;
    }

    private bool TriangularGreaterThan(long n, long value)
    {
        long a = n;
        long b = n + 1;

        if ((a & 1) == 0)
            a /= 2;
        else
            b /= 2;

        // Compare a * b with value without overflowing.
        return a > value / b;
    }
}
