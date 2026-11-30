namespace PhexToken;

public enum BpeInputOptions
{
    None = 0,
    WhiteSpaces = 1,
    Symbols = 2,
    EightDigits = 3
}

public enum BpeOutpuOptions
{
    None = 0,
    WhiteSpaces = 1,
    Symbols = 2,
    EightDigits = 3
}

public enum BpeFilterOptions
{
    None = 0,
    NoNumbers = 1,
    NoWhiteSpaces = 2,
    NoSymbols = 3,
    OnlyLetters = 4
}