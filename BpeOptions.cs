namespace PhexToken;

public enum BpeInputOptions
{
    None = 0,
    WhiteSpaces = 1,
    Symbols = 2,
    EightDigits = 3,
    EightDigitWhiteSpace = 4
}

public enum BpeOutputOptions
{
    None = 0,
    WhiteSpaces = 1,
    Symbols = 2,
    EightDigits = 3,
    EightDigitWhiteSpace = 4
}

[Flags]
public enum BpeFilterOptions
{
    None = 0,
    NoNumbers = 1,
    NoWhiteSpaces = 2,
    NoSymbols = 3,
    OnlyLetters = 4
}