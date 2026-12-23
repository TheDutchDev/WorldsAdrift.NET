using System.Globalization;
using System.Text.RegularExpressions;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>Names designs. Players of the original game found out that most of the name tells how good the design is.</summary>
internal sealed partial class DesignNamer(IDesignCatalog designs, Random random)
{
    private const string Casing = "casing";
    private const string Number = "number";
    private const string Surplus = "+";
    private const int HighestNumber = 9;

    public DesignName NameFor(DesignRecipe recipe, IReadOnlyDictionary<string, int> stats)
    {
        CasingName casing = CasingFor(recipe, stats);
        Dictionary<string, GradeName> grades = designs.Grades
            .Where(grade => recipe.NamePattern.Contains($"{{{grade.Key}}}", StringComparison.Ordinal))
            .ToDictionary(grade => grade.Key, grade => grade.Value.Last(name => name.Fits(casing, stats)));
        string title = Placeholder().Replace(recipe.NamePattern, match => match.Groups["part"].Value switch
        {
            Casing => casing.Name,
            Number => random.Next(1, HighestNumber + 1).ToString(CultureInfo.InvariantCulture),
            string part when match.Groups["surplus"].Value == Surplus => grades[part].LetterFor(stats).ToString(),
            string part => grades.TryGetValue(part, out GradeName? grade) ? grade.Name : random.Pick(recipe.Words[part]),
        });
        return new DesignName(title, grades.Values.SelectMany(grade => grade.Modules).ToDictionary());
    }

    private CasingName CasingFor(DesignRecipe recipe, IReadOnlyDictionary<string, int> stats)
    {
        string best = stats.MaxBy(stat => stat.Value).Key;
        CasingName[] fitting = [.. recipe.FirstNames.Where(name => name.BestStats.Contains(best))];
        return random.Pick(fitting.Length > 0 ? fitting : recipe.FirstNames);
    }

    [GeneratedRegex(@"\{(?<part>\w+)(?<surplus>\+?)\}")]
    private static partial Regex Placeholder();
}
