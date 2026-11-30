namespace PhexToken;

public class BpeFile : BPE
{
    private string sDirectoryPath;
    private string sFilePath;

    /// <summary>
    /// Create File Tokenizer without any Vocabulary or MergeOrder
    /// Sets "bin/.../Outputs" as Output file
    /// </summary>
    public BpeFile()
        : base()
    {
        sDirectoryPath = "Outputs";
    }

    /// <summary>
    /// Load File Tokenizer without any Vocabulary or MergeOrder
    /// Sets "bin/.../Outputs" as Output file
    /// </summary>
    /// <param name="sPreTrainPath">Path of the Vocabulary and MergeOrder pretraining</param>
    public BpeFile(string sPreTrainPath)
        : base(sPreTrainPath)
    {
        sDirectoryPath = "Outputs";
    }
    
    /// <summary>
    /// Load File Tokenizer with pretrained Vocabulary and MergeOrder
    /// </summary>
    /// <param name="sPreTrainPath">Path of the Vocabulary and MergeOrder pretraining</param>
    /// <param name="sDirecPath">Path that the Data should be Exported to</param>
    public BpeFile(string sPreTrainPath, string sDirecPath)
        : this(sPreTrainPath)
    {
        sDirectoryPath = sDirecPath.Replace('\\', '/');
    }
    
    ///////////// public access to Encode() \\\\\\\\\\\\\\
    // input = string
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in File
    /// </summary>
    /// <param name="InputLine">Data that should be Encoded</param>
    public void Encode(string InputLine) => encode(new List<string>() { InputLine });
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in File
    /// </summary>
    /// <param name="InputLine">Data that should be Encoded</param>
    /// <param name="OutputOptions">Select the Format your Data will be Output</param>
    public void Encode(string InputLine, BpeOutputOptions OutputOptions) => encode(new List<string>() { InputLine }, OutputOptions); // Second Parameter for OutputOptions
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in File
    /// </summary>
    /// <param name="InputLine">Data that should be Encoded</param>
    /// <param name="FilterOptions">Filter your Encoding Data, using the FilterOptions</param>
    public void Encode(string InputLine, BpeFilterOptions FilterOptions) => encode(new List<string>() { InputLine }, BpeOutputOptions.None , FilterOptions); // Second Parameter for FilterOptions
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in File
    /// </summary>
    /// <param name="InputLine">Data that should be Encoded</param>
    /// <param name="OutputOptions">Select the Format your Data will be Output</param>
    /// <param name="FilterOptions">Filter your Encoding Data, using the FilterOptions</param>
    public void Encode(string InputLine, BpeOutputOptions OutputOptions, BpeFilterOptions FilterOptions) => encode(new List<string>() { InputLine }, OutputOptions, FilterOptions); // Second Parameter for OutputOptions and third Parameter for FilterOptions
    
    // input = List of string
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in File
    /// </summary>
    /// <param name="InputLines">Data that should be Encoded</param>
    public void Encode(List<string> InputLines) => encode(InputLines);
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in File
    /// </summary>
    /// <param name="InputLines">Data that should be Encoded</param>
    /// <param name="OutputOptions">Select the Format your Data will be Output</param>
    public void Encode(List<string> InputLines, BpeOutputOptions OutputOptions) => encode(InputLines, OutputOptions); // Second Parameter for OutputOptions
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in File
    /// </summary>
    /// <param name="InputLines">Data that should be Encoded</param>
    /// <param name="FilterOptions">Filter your Encoding Data, using the FilterOptions</param>
    public void Encode(List<string> InputLines, BpeFilterOptions FilterOptions) => encode(InputLines, BpeOutputOptions.None, FilterOptions); // Second Parameter for FilterOptions
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in File
    /// </summary>
    /// <param name="InputLines">Data that should be Encoded</param>
    /// <param name="OutputOptions">Select the Format your Data will be Output</param>
    /// <param name="FilterOptions">Filter your Encoding Data, using the FilterOptions</param>
    public void Encode(List<string> InputLines, BpeOutputOptions OutputOptions, BpeFilterOptions FilterOptions) => encode(InputLines, OutputOptions, FilterOptions); // Second Parameter for OutputOptions and third Parameter for FilterOptions
    //
    /*\\\\\\\\\\\\\\ public access to Encode() /////////////*/
    
    ///////////// public access to Decode() \\\\\\\\\\\\\\
    // input = string
    /// <summary>
    /// Decodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in Console
    /// </summary>
    /// <param name="InputLine">Data that should be Decoded</param>
    public void Decode(string InputLine) => decode(new List<string>() { InputLine });
    /// <summary>
    /// Decodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in Console
    /// </summary>
    /// <param name="InputLine">Data that should be Decoded</param>
    /// <param name="InputOptions">Select the Format you will Input your Data</param>
    public void Decode(string InputLine, BpeInputOptions InputOptions) => decode(new List<string>() { InputLine }, InputOptions);
    
    // input = List of string
    /// <summary>
    /// Decodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in Console
    /// </summary>
    /// <param name="InputLines">Data that should be Decoded</param>
    public void Decode(List<string> InputLines) => decode(InputLines);
    /// <summary>
    /// Decodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// Outputs them in Console
    /// </summary>
    /// <param name="InputLines">Data that should be Decoded</param>
    /// <param name="InputOptions">Select the Format you will Input your Data</param>
    public void Decode(List<string> InputLines, BpeInputOptions InputOptions) => decode(InputLines, InputOptions);
    //
    /*\\\\\\\\\\\\\\ public access to Decode() /////////////*/
    
    ///////////// private Methods \\\\\\\\\\\\\\
    // Method to Encode Text and Output it to a File
    private void encode(List<string> lInputLines, BpeOutputOptions outputOptions = BpeOutputOptions.None, BpeFilterOptions filterOptions = BpeFilterOptions.None)
    {
        // Tokenize the entire Inputs using TokenizeText()
        List<List<List<string>>> lllInputElements = TokenizeText(lInputLines, filterOptions);

        // checks if the set directory does not exist => creates it
        if (!Directory.Exists(sDirectoryPath))
            Directory.CreateDirectory(sDirectoryPath);
        
        // creates a StreamWriter for the OutputFile of the Encoding Process 
        StreamWriter swStream = new StreamWriter(File.Open($"{sDirectoryPath}/Encode.txt", FileMode.Create));
        
        // Loop through each InputLine
        foreach (var llLineElements in lllInputElements)
        {
            // Variable for the Lines text
            string sLineNumbers = "";

            // Loop through each Word of the current InputLine
            foreach (var lWordElement in llLineElements)
            {
                // Loop through each token of the current Word
                foreach (var token in lWordElement)
                {
                    // checking for OutputOptions => Transforming the string to ID + adding OutputOption Formating to the individual Token
                    switch (outputOptions)
                    {
                        case BpeOutputOptions.Symbols:
                            sLineNumbers += $"{TokenToId[token].ToString()}+"; break; // adds ID of token + '+'
                        case BpeOutputOptions.WhiteSpaces:
                        case BpeOutputOptions.None:
                            sLineNumbers += $"{TokenToId[token].ToString()} "; break; // adds ID of token + Whitespace
                        case BpeOutputOptions.EightDigits:
                        case BpeOutputOptions.EightDigitWhiteSpace:
                            sLineNumbers += $"{TokenToId[token].ToString("D8")}"; break; // adds ID of token in 8 digits format
                        default: 
                            sLineNumbers += $"{TokenToId[token].ToString()}"; break; // adds just the default ID
                    }
                }

                // checking for OutputOptions => Finishing the Word consisting of Tokens with special option formations
                switch (outputOptions)
                {
                    case BpeOutputOptions.EightDigitWhiteSpace:
                        sLineNumbers += " "; break; // adds whitespace to end of word
                    case BpeOutputOptions.Symbols:
                        sLineNumbers += "-"; break; // adds '-' to end of word
                    default: break;
                }
            }
            // Write Line into the stream
            swStream.WriteLine(sLineNumbers);
        }
        // closes Streamwriter
        swStream.Close();
    }
    // Method to Decode Text and Output it to a File
    private void decode(List<string> lInputLines, BpeInputOptions inputOptions = BpeInputOptions.None)
    {
        // checks if the set directory does not exist => creates it
        if (!Directory.Exists(sDirectoryPath))
            Directory.CreateDirectory(sDirectoryPath);
        
        // creates a StreamWriter for the OutputFile of the Decoding Process 
        StreamWriter swStream = new StreamWriter(File.Open($"{sDirectoryPath}/Decode.txt", FileMode.Create));
        
        // Loop through each InputLine
        foreach (var sInputLine in lInputLines)
        {
            // Variable for the Decoded Lines Text
            string sDecodedLineText = "";

            // Variable for the Array of Words in the InputLine
            string[] lWordsA = null;

            // checks for InputOptions related formations necessary for the decoding process 
            switch (inputOptions)
            {
                case BpeInputOptions.WhiteSpaces:
                case BpeInputOptions.None:
                case BpeInputOptions.EightDigitWhiteSpace:
                    lWordsA = sInputLine.Split(' '); break; // splits at every whitespace
                case BpeInputOptions.Symbols:
                    lWordsA = sInputLine.Split('-'); break; // splits at every '-'
                case BpeInputOptions.EightDigits:
                    lWordsA = new[] { sInputLine }; // hands over to following process
                    break;
                default: break;
            }

            // checks for Null exceptions from Array of Words => throws exception
            if (lWordsA == null)
                throw new ArgumentNullException("Input Error: Filters");
            else
            {
                // Loop through each individual word
                foreach (var lWord in lWordsA)
                {
                    // Variable for the Decoded Words Text
                    string sDecodedWordText = "";
                    
                    // Variable for the Array of Tokens in the Word
                    string[] sTokenA;

                    // checks for special InputOptions related Formations necessary for the split into Tokens
                    switch (inputOptions)
                    {
                        case BpeInputOptions.EightDigits:
                        case BpeInputOptions.EightDigitWhiteSpace:
                            int iToken = lWord.Length / 8; //checks how many Tokens the Input consists of
                            sTokenA = new string[iToken]; // initializes the sTokenA array
                            for (int i = 0; i < iToken; i++) // Loop through each Token (consist of 8 letters / numbers)
                                sTokenA[i] = lWord.Substring(i * 8, 8); // adds the Token to sTokenA at position i (token position)
                            break;
                        case BpeInputOptions.Symbols:
                            sTokenA = lWord.Split('+'); break; // splits at '+'
                        default:
                            sTokenA = new[] { lWord }; break; // hands over the Word as individual Token
                    }
                    
                    // Loop through each Token of the Word (split by symbol '+')
                    foreach (var sToken in sTokenA)
                    {
                        // checks if Token (string) can be Parsed to int => checks if TokenID is in range of Vocabulary => adds it to DecodedWordText
                        if (int.TryParse(sToken, out int iTokenID) && IdToToken.TryGetValue(iTokenID, out string token))
                            sDecodedWordText += $"{token}";
                    }

                    // adds the Decoded Words Text to the Decoded Lines Text + adds a space afterward 
                    sDecodedLineText += $"{sDecodedWordText} ";
                }
            }
            
            // Write Line into the stream
            swStream.WriteLine(sDecodedLineText);
        }
        
        // closes Streamwriter
        swStream.Close();
    }
    //
    /*\\\\\\\\\\\\\\ private Methods /////////////*/
}