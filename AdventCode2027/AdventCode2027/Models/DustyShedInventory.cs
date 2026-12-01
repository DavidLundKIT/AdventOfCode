namespace AdventCode2027.Models;

public class DustyShedInventory
{
    public Dictionary<int, int> Dict { get; set; }
    public DustyShedInventory(List<int> lines)
    {
        Dict = new Dictionary<int, int>();
        foreach (var line in lines)
        {
            if (!Dict.ContainsKey(line))
            {
                Dict.Add(line, 1);
            }
            else
            {
                Dict[line]++;
            }
        }
    }

    public int GetMaxProductOfTopN(int n)
    {
        var maxValues = Dict.ToArray().OrderByDescending(x => x.Value).Take(n).ToArray();
        if (maxValues.Length == 0)
        {
            throw new InvalidOperationException("No values found in the inventory.");
        }
        int result = 1;
        foreach (var item in maxValues)
        {
            result *= item.Key;
        }
        return result;
    }

    public int GetMinProductOfTopN(int n)
    {
        var minValues = Dict.ToArray().OrderBy(x => x.Value).Take(n).ToArray();
        if (minValues.Length == 0)
        {
            throw new InvalidOperationException("No values found in the inventory.");
        }
        int result = 1;
        foreach (var item in minValues)
        {
            result *= item.Key;
        }
        return result;
    }
}
