using System;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using AdventOfCode.Common;

namespace AdventOfCode._2026.Days;

public class Day05(string day) : Day
{
    private readonly string _day = day;

    public override string SolvePart1()
    {

        var buttons = ReadInput(_day, FileType.Input)[0].Split(" ");

        var permutations = new List<List<string>>();
        dfs([]);

        void dfs(List<string> currentPermutation)
        {
            if (currentPermutation.Count == 3)
            {
                return;
            }

            foreach (var button in buttons)
            {
                List<string> newPermutation = [.. currentPermutation];
                newPermutation.Add(button);
                permutations.Add(newPermutation);
                dfs(newPermutation);
            }
        }

        var uniqueNums = new HashSet<int>();
        foreach (var permutation in permutations)
        {
            var result = "0";
            foreach (var button in permutation)
            {
                switch (button[1])
                {
                    case '*': //multiply
                        var intResultMult = int.Parse(result) * int.Parse(button[2].ToString());
                        result = intResultMult.ToString();
                        break;
                    case '/': //divide

                        var intResultDiv = int.Parse(result) / int.Parse(button[2].ToString());
                        result = intResultDiv.ToString();
                        break;
                    case 'o': //oct

                        var resultInt = int.Parse(result);
                        result = Convert.ToString(resultInt, 8);
                        break;
                    case 'b': //bksp

                        result = result[..^1];
                        if (string.IsNullOrEmpty(result))
                        {
                            result = "0";
                        }
                        break;
                    default:
                        switch (button[2])
                        {
                            case '-': //replace

                                result = result.Replace(button[1], button[4]);
                                break;
                            default: // just a number
                                if (result == "0")
                                {
                                    result = button[1].ToString();
                                }
                                else
                                {
                                    result += button[1];

                                }
                                break;
                        }
                        break;
                }
            }
            uniqueNums.Add(int.Parse(result));
        }
        return uniqueNums.Sum().ToString();
    }

    public override string SolvePart2()
    {
        return "";
    }
}
