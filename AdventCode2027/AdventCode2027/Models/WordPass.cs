namespace AdventCode2027.Models;

public class WordPass
{
    public WordPass(string seed, int passwordStart, int passwordLength)
    {
        Seed = seed;
        PasswordStart = passwordStart;
        PasswordLength = passwordLength;
    }

    public string Seed { get; }
    public int PasswordStart { get; }
    public int PasswordLength { get; }

    public string GeneratePassword()
    {
        int iter = 1;
        string passBlock = Seed;

        do
        {
            var temp = passBlock.Substring(iter - 1, iter).ToCharArray().Reverse();
            passBlock = passBlock + string.Join("", temp);
            iter++;
        } while (passBlock.Length <= PasswordStart + PasswordLength);
        return passBlock.Substring(PasswordStart - 1, PasswordLength);
    }
}
