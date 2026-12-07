namespace PhexToken;

public enum BpeInputOptions
{
    WhiteSpaces = 0,
    Symbols = 1,
    EightDigits = 2,
    EightDigitWhiteSpace = 3
}

public enum BpeOutputOptions
{
    WhiteSpaces = 0,
    Symbols = 1,
    EightDigits = 2,
    EightDigitWhiteSpace = 3
}

[Flags]
public enum BpeFilterOptions
{
    /// <summary>
    /// no filter selected
    /// </summary>
    None = 0,
    /// <summary>
    /// filters Whitespaces
    /// </summary>
    WhiteSpaces = 1,
    /// <summary>
    /// filters Punctuation symbols
    /// </summary>
    /// <example>. , ; : ! ? " ' ` ( ) [ ] { } < > / \</example>
    Punctuation = 2,
    /// <summary>
    /// filters general symbols
    /// </summary>
    /// <example>@ # & _ | ~ ^ ° § ¤ © ® ™</example>
    Symbols = 4,
    /// <summary>
    /// filters currency symbols
    /// </summary>
    /// <example>$ € £ ¥ ¢ ₽ ₹ ₩ ₺ ₴</example>
    Currency = 8,
    /// <summary>
    /// filters mathematical symbols
    /// </summary>
    /// <example>+ - * / = % ± × ÷ ≠ < > ≤ ≥ ≈ ∞ √ ∑ ∏ ∫</example>
    Math = 16,
    /// <summary>
    /// filters number symbols
    /// </summary>
    /// <example>0 1 2 3 4 5 6 7 8 9 </example>
    Numbers = 32,
    /// <summary>
    /// filters letters
    /// </summary>
    /// <example>a A b B c C d D e E f F g G h H i I j J k K l L m M n N o O p P q Q r R s S t T u U v V w W x X y Y z Z</example>
    Letters = 64,
    /// <summary>
    ///  filters lower Letters
    /// </summary>
    /// <example>a b c d e f g h i j k l m n o p q r s t u v w</example>
    LowerLetters = 128,
    /// <summary>
    /// filters upper Letters
    /// </summary>
    /// <example>A B C D E F G H I J K L M N O P Q R S T U V W</example>
    Upperletters = 256,
    /// <summary>
    /// filters special Letters
    /// </summary>
    /// <example>ä Ä ö Ö ü Ü ß à á â ã å è é ê ë ì í î ï ò ó ô õ ù ú û ç ñ</example>
    SpecialLetters = 512
}