using System.Text.Json;

namespace PhexToken;

public static class FilterHandler
{
    ///////////// public access to DeserializeFilter \\\\\\\\\\\\\
    //
    /// <summary>
    /// load filter from Letters.json
    /// </summary>
    /// <returns>Filterset for letters</returns>
    public static List<char>? Letters() =>
        DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "Letters.json"));
    /// <summary>
    /// load filter from LowerLetters.json
    /// </summary>
    /// <returns>Filterset for lower letters</returns>
    public static List<char>? LowerLetters() => DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "LowerLetters.json"));
    /// <summary>
    /// load filter from UpperLetters.json
    /// </summary>
    /// <returns>Filterset for upper letters</returns>
    public static List<char>? UpperLetters() => DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "UpperLetters.json"));
    /// <summary>
    /// load filter from SpecialLetters.json
    /// </summary>
    /// <returns>Filterset for special letters</returns>
    public static List<char>? SpecialLetters() =>
        DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "SpecialLetters.json"));
    /// <summary>
    /// load filter from Numbers.json
    /// </summary>
    /// <returns>Filterset for numbers</returns>
    public static List<char>? Numbers() =>
        DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "Numbers.json"));
    /// <summary>
    /// load filter from Symbols.json
    /// </summary>
    /// <returns>Filterset for symbols</returns>
    public static List<char>? Symbols() =>
        DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "Symbols.json"));
    /// <summary>
    /// load filter from Punctuation.json
    /// </summary>
    /// <returns>Filterset for punctuation</returns>
    public static List<char>? Punctuation() =>
        DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "Punctuation.json"));
    /// <summary>
    /// load filter from Math.json
    /// </summary>
    /// <returns>Filterset for math</returns>
    public static List<char>? Math() =>
        DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "Math.json"));
    /// <summary>
    /// load filter from Currency.json
    /// </summary>
    /// <returns>Filterset for currency</returns>
    public static List<char>? Currency() =>
        DeserializeFilter(Path.Combine(AppContext.BaseDirectory, "CodeSpaces", "Currency.json"));
    //
    /*\\\\\\\\\\\\\\ public access to DeserializeFilter /////////////*/
    
    ///////////// private Methods \\\\\\\\\\\\\
    //
    private static List<char>? DeserializeFilter(string filterPath)
    {
        // variable for the all the text inside the .json
        string jsonString = File.ReadAllText(filterPath);
        
        // variable for the Filter Deserialized from the .json
        CharacterFilter filter = JsonSerializer.Deserialize<CharacterFilter>(jsonString)!;

        // return the FilterItems
        return filter.FilterItems;
    }
    //
    /*\\\\\\\\\\\\\\ private Methods /////////////*/
    
    // class for the structure of Filters
    private sealed class CharacterFilter
    {
        public List<char>? FilterItems { get; set; }
    }
}

