namespace PhexToken;

public class Bpe
{
    private readonly MergeOrder _mMerges;
    protected readonly Dictionary<int, string?> IdToToken;
    protected readonly Dictionary<string, int> TokenToId;
    
    ///////////// Constructor \\\\\\\\\\\\\
    //
    /// <summary>
    /// Create Tokenizer without any Vocabulary or MergeOrder
    /// </summary>
    protected Bpe()
    {
        _mMerges = new MergeOrder();
        IdToToken = _mMerges.VTokenVocabulary.IdToToken;
        TokenToId = _mMerges.VTokenVocabulary.TokenToId;
    }
    /// <summary>
    /// Load Tokenizer with pretrained Vocabulary and MergeOrder
    /// </summary>
    /// <param name="sDirectoryPath">Path of the Vocabulary and MergeOrder</param>
    public Bpe(string sDirectoryPath)
    {
        _mMerges = new MergeOrder(sDirectoryPath);
        IdToToken = _mMerges.VTokenVocabulary.IdToToken;
        TokenToId = _mMerges.VTokenVocabulary.TokenToId;
    }
    //
    /*\\\\\\\\\\\\\\ Constructor /////////////*/

    ///////////// public access to train \\\\\\\\\\\\\
    // input = string
    /// <summary>
    /// Trains the BPE Tokenizer specific Vocabulary and MergeOrder
    /// </summary>
    /// <param name="inputLine">Training Data as fluent phrases</param>
    public void Train(string inputLine) => TrainTokenizer([inputLine]);
    /// <summary>
    /// Trains the BPE Tokenizer specific Vocabulary and MergeOrder
    /// </summary>
    /// <param name="inputLine">Training Data as fluent phrases</param>
    /// <param name="maxTokens">Limits the amount of trainable tokens</param>
    public void Train(string inputLine, int maxTokens) => TrainTokenizer([inputLine], maxTokens); // Second Parameter for MaxVocabulary Size
    /// <summary>
    /// Trains the BPE Tokenizer specific Vocabulary and MergeOrder
    /// </summary>
    /// <param name="inputLine">Training Data as fluent phrases</param>
    /// <param name="filterOptions">Filter your Training Data, using these Rulesets</param>
    public void Train(string inputLine, BpeFilterOptions filterOptions) =>
        TrainTokenizer([inputLine], 100000, filterOptions); // Second Parameter for FilterOptions
    /// <summary>
    /// Trains the BPE Tokenizer specific Vocabulary and MergeOrder
    /// </summary>
    /// <param name="inputLine">Training Data as fluent phrases</param>
    /// <param name="maxTokens">Limits the amount of trainable tokens</param>
    /// <param name="filterOptions">Filter your Training Data, using these Rulesets</param>
    public void Train(string inputLine, int maxTokens, BpeFilterOptions filterOptions) =>
        TrainTokenizer([inputLine], maxTokens, filterOptions); // Second Parameter for MaxVocabulary Size and Third Parameter for FilterOptions
    
    // input = List of strings
    /// <summary>
    /// Trains the BPE Tokenizer specific Vocabulary and MergeOrder
    /// </summary>
    /// <param name="inputLines">Training Data as fluent phrases</param>
    public void Train(List<string> inputLines) => TrainTokenizer(inputLines);

    /// <summary>
    /// Trains the BPE Tokenizer specific Vocabulary and MergeOrder
    /// </summary>
    /// <param name="inputLines">Training Data as fluent phrases</param>
    /// <param name="maxTokens">Limits the amount of trainable tokens</param>
    /// <param name="filterOptions"></param>
    public void Train(List<string> inputLines, int maxTokens, int filterOptions) => TrainTokenizer(inputLines, maxTokens); // Second Parameter for MaxVocabulary Size
    /// <summary>
    /// Trains the BPE Tokenizer specific Vocabulary and MergeOrder
    /// </summary>
    /// <param name="inputLines">Training Data as fluent phrases</param>
    /// <param name="filterOptions">Filter your Training Data, using the FilterOptions</param>
    public void Train(List<string> inputLines, BpeFilterOptions filterOptions) =>
        TrainTokenizer(inputLines, 100000, filterOptions); // Second Parameter for FilterOptions
    /// <summary>
    /// Trains the BPE Tokenizer specific Vocabulary and MergeOrder
    /// </summary>
    /// <param name="inputLines">Training Data as fluent phrases</param>
    /// <param name="maxTokens">Limits the amount of trainable tokens</param>
    /// <param name="filterOptions">Filter your Training Data, using the FilterOptions</param>
    public void Train(List<string> inputLines, int maxTokens, BpeFilterOptions filterOptions) =>
        TrainTokenizer(inputLines, maxTokens, filterOptions); // Second Parameter for MaxVocabulary Size and Third Parameter for FilterOptions
    //
    /*\\\\\\\\\\\\\\ public access to train /////////////*/
    
    ///////////// public access to LEncode() \\\\\\\\\\\\\\
    // input = string
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// </summary>
    /// <param name="inputLine">Data that should be Encoded</param>
    /// <returns>Encoded Data in form of ints</returns>
    public List<int> Encode(string inputLine) => LEncode([inputLine]);
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// </summary>
    /// <param name="inputLine">Data that should be Encoded</param>
    /// <param name="filterOptions">Filter your Encoding Data, using the FilterOptions</param>
    /// <returns>Encoded Data in form of ints</returns>
    public List<int> Encode(string inputLine, BpeFilterOptions filterOptions) => LEncode([inputLine], filterOptions); // second Parameter for Filters
    
    // input = List of strings
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// </summary>
    /// <param name="inputLines">Data that should be Encoded</param>
    /// <returns>Encoded Data in form of ints</returns>
    public List<int> Encode(List<string> inputLines) => LEncode(inputLines);
    /// <summary>
    /// Encodes Inputs according to the Vocabulary and MergeOrder from the Tokenizer
    /// </summary>
    /// <param name="inputLines">Data that should be Encoded</param>
    /// <param name="filterOptions">Filter your Encoding Data, using the FilterOptions</param>
    /// <returns>Encoded Data in form of ints</returns>
    public List<int> Encode(List<string> inputLines, BpeFilterOptions filterOptions) => LEncode(inputLines, filterOptions); // second Parameter for Filters
    //
    /*\\\\\\\\\\\\\\ public access to LEncode() /////////////*/
    
    ///////////// public access to LDecode() \\\\\\\\\\\\\\
    // input = int
    /// <summary>
    /// Decodes Inputs according to the Vocabulary from the Tokenizer
    /// </summary>
    /// <param name="inputId">Data that should be Decoded</param>
    /// <returns>Decoded Data in form of strings</returns>
    public List<string> Decode(int inputId) => LDecode([inputId]);
    
    // input = List of int
    /// <summary>
    /// Decodes Inputs according to the Vocabulary from the Tokenizer
    /// </summary>
    /// <param name="inputIDs">Data that should be Decoded</param>
    /// <returns>Decoded Data in form of strings</returns>
    public List<string> Decode(List<int> inputIDs) => LDecode(inputIDs);
    //
    /*\\\\\\\\\\\\\\ public access to LDecode() /////////////*/

    ///////////// private Methods \\\\\\\\\\\\\\
    // Method to Train the BPE class how to form Tokens
    private void TrainTokenizer(List<string> lInputLines, int iMaxTokens = 100000, BpeFilterOptions filterOptions = BpeFilterOptions.None)
    {
        // checks for empty Inputs => throws new NullReferenceException
        if (lInputLines == null)
            throw new NullReferenceException();
        
        // Dictionary for each words Letters and Frequents
        Dictionary<string, int> dWordFrequenzys = new Dictionary<string, int>();
        Dictionary<string, List<string>> dWordElements = new Dictionary<string, List<string>>();

        List<string> lFilteredInputLines = Filter(lInputLines, filterOptions);
        
        // loops trough every Line in lInputLines to get each Words patter and Frequenzys
        foreach (var sInputLineRaw in lFilteredInputLines)
        {
            // Variable for the current InputLine
            var sInputLine = sInputLineRaw;
            
            // loops through all Words in each sInputLine
            foreach (var sInputWord in sInputLine.Split('\u2063', StringSplitOptions.RemoveEmptyEntries))
            {
                // checks for InputWord in dWordFrequenzys => sets it to 0 if not => increases by 1
                dWordFrequenzys[sInputWord] = dWordFrequenzys.TryGetValue(sInputWord, out int iFrequenz) ? iFrequenz+1 : 1;

                // checks if the current Word got wasn't yet split in its letters
                if (!dWordElements.ContainsKey(sInputWord))
                {
                    // List of strings for each letter of a Word
                    List<string> lWordLetters = new List<string>();
                    
                    // loops trough each letter of the word
                    foreach (var t in sInputWord)
                    {
                        // turns letter back into string format
                        string sChar = t.ToString();
                        
                        // checks for a new Letter as Token => adds it to Both Dictionarys
                        if (!TokenToId.ContainsKey(sChar))
                        {
                            TokenToId[sChar] = TokenToId.Count+1;
                            IdToToken[IdToToken.Count+1] = sChar;
                        }
                        
                        // adds Letter to the letter List
                        lWordLetters.Add(t.ToString());
                    }
                    // adds the new word to the word contents Dictionary
                    dWordElements.Add(sInputWord, lWordLetters);
                }                
            }
        }

        // loop for the entire Learning process
        for (int j = 0; j < iMaxTokens; j++)
        {
            // Dictionary for the combination of each possible new Letter
            Dictionary<(string, string), int> dNewLetterCombinations = new Dictionary<(string, string), int>();
            
            // loops trough each word frequency tuple
            foreach (var (word, frequency) in dWordFrequenzys)
            {
                // gets all letters / tokens of the current word (from Dictionary)
                var symbols = dWordElements[word];
                
                // loop trough every single letter / tokens of the word
                for(int i = 0; i< symbols.Count-1; i++)
                {
                    // tuple for the new combination of letters / tokens
                    var paar = (symbols[i], symbols[i + 1]);
                    
                    // checks for tuple in dNewLetterCombination => sets it to 0 if not existent => increase it by 1
                    dNewLetterCombinations[paar] = dNewLetterCombinations.TryGetValue(paar, out int iCurrentFrequenzy) ? iCurrentFrequenzy + frequency : frequency;
                }
            }

            // checks if any new combinations where found, if not ends the training
            if (dNewLetterCombinations.Count == 0)
                break;

            // gets KeyValuePair with the highest Frequency inside dNewLetterCombinations => extracts items
            var tNewFoundCombination = dNewLetterCombinations.Aggregate((best, current) => current.Value > best.Value ? current : best);
            var sNewVocabulary = tNewFoundCombination.Key.Item1 + tNewFoundCombination.Key.Item2;
            
            // loop to apply the new MergeRule to every stored Word 
            foreach (var tWordElements in dWordElements.Keys.ToList())
            {
                // list to fill up with the new order of letters and the old list
                List<string> lNewTokens = new List<string>();
                var lOldTokens = dWordElements[tWordElements];
                
                // loop trough every Token of the old list
                for (int i = 0; i < lOldTokens.Count; i++)
                {
                    // checks if the combination of Token[i] and the Token behind form the new MergeRule => adds the new word or Token[i]
                    if (i < lOldTokens.Count - 1 && lOldTokens[i] == tNewFoundCombination.Key.Item1 && lOldTokens[i + 1] == tNewFoundCombination.Key.Item2)
                    {
                        lNewTokens.Add(sNewVocabulary);
                        i++;
                    }
                    else
                        lNewTokens.Add(lOldTokens[i]);
                }
                // updates the old Token combination fot the word to the new one
                dWordElements[tWordElements] = lNewTokens;
            }

            // checks if the new-found top Token Combination is already Existing
            bool bVokabExists = false;
            for(int i = 0; i < _mMerges.LMergeOrder.Count; i++)
                if (_mMerges.LMergeOrder[i].sCombinedToken == sNewVocabulary && _mMerges.LMergeOrder[i].sLeftToken == tNewFoundCombination.Key.Item1 && _mMerges.LMergeOrder[i].sRightToken == tNewFoundCombination.Key.Item2)
                    bVokabExists = true;
            
            // checks the result of the check above
            if (!bVokabExists && !TokenToId.ContainsKey(sNewVocabulary))
            {
                // Updates MergeOrder and both Dictionary with the new Vocabulary / MergeRule
                _mMerges.LMergeOrder.Add((tNewFoundCombination.Key.Item1, tNewFoundCombination.Key.Item2, sNewVocabulary));
                TokenToId[sNewVocabulary] = TokenToId.Count + 1;
                IdToToken[IdToToken.Count + 1] = sNewVocabulary;
                
                // Ouputs Console Information towards the new MergeRule
                Console.WriteLine($"> {_mMerges.LMergeOrder.Count} => {sNewVocabulary} : {tNewFoundCombination.Key} : {tNewFoundCombination.Value}");
            }
        }
        // Outputs the total Amount of all MergeRules created => Saves them trough mMerges
        Console.WriteLine($"\nAmount: {_mMerges.LMergeOrder.Count}");
        _mMerges.TrySaveMergeOrder();
    }

    // Method to Encode a List of strings to a List of ints
    private List<int> LEncode(List<string> lInputs, BpeFilterOptions bpefilterOptions = BpeFilterOptions.None)
    {
        // checks for empty Inputs => throws NullReferenceException
        if (lInputs == null)
            throw new NullReferenceException();
        
        // List containing more Lists until reaching individual Tokens / Letters => gain by TokenizeText() + List for the Encoded Tokens
        List<List<List<string>>> lllTokens = TokenizeText(lInputs, bpefilterOptions);
        List<int> lEncodedTokens = new List<int>();
        
        // looping trough each part of lllTokens to loop each individual Token => Converting it to its ID
        foreach (var llTokens in lllTokens)
            foreach (var lTokens in llTokens)
                foreach (var sToken in lTokens)
                    lEncodedTokens.Add(TokenToId[sToken]);
        
        // returns the Encoded text
        return lEncodedTokens;
    }
    
    // Method to Decode a List of ints to a List of strings
    private List<string> LDecode(List<int> lIDs)
    {
        // checks for empty Inputs => throws NullReferenceException
        if (lIDs == null)
            throw new NullReferenceException();
        
        // list for the decoded Tokens
        List<string> lDecodedTokens = new List<string>();

        // loops through the entire IDs list and converts it into the specific Token
        foreach (var iId in lIDs)
            lDecodedTokens.Add(IdToToken[iId]);
        
        // returns the decoded Text
        return lDecodedTokens;
    }
    
    // Method to Filter a List of strings
    private List<string> Filter(List<string> lInputs, BpeFilterOptions filterOptions = BpeFilterOptions.None)
    {
        // checks for empty Inputs => throws NullReferenceException
        if (lInputs == null)
            throw new NullReferenceException();

        // checks if no filter is selected => returns the input unfiltered
        if (filterOptions == BpeFilterOptions.None)
            return lInputs;

        // Variable for the filtered Inputs
        List<string> lFilteredInputs = new List<string>();
        
        // Variable for the Letters that should be filtered: before calling the filterHandler for filter List, checks if its needed 
        List<char>? lLowerLetters = filterOptions == BpeFilterOptions.LowerLetters ? FilterHandler.LowerLetters() : null;
        List<char>? lUpperLetters = filterOptions == BpeFilterOptions.Upperletters ? FilterHandler.UpperLetters() : null;
        List<char>? lLetters = filterOptions == BpeFilterOptions.Letters ? FilterHandler.Letters() : null;
        List<char>? lSpecialLetters = filterOptions == BpeFilterOptions.SpecialLetters ? FilterHandler.Letters() : null;
        List<char>? lNumbers = filterOptions == BpeFilterOptions.Numbers ? FilterHandler.Numbers() : null;
        List<char>? lPunctuation = filterOptions == BpeFilterOptions.Punctuation ? FilterHandler.Punctuation() : null;
        List<char>? lSymbols = filterOptions == BpeFilterOptions.Symbols ? FilterHandler.Symbols() : null;
        List<char>? lMath = filterOptions == BpeFilterOptions.Math ? FilterHandler.Math() : null;
        List<char>? lCurrency = filterOptions == BpeFilterOptions.Currency ? FilterHandler.Currency() : null;

        // Loop through each Inputline in lInputs
        foreach (var sInput in lInputs)
        {
            // Mark the Whitespace spots as space between words using \u2063 (also called invisible Symbol)
            string sParallelInput = sInput.Replace(" ", "\u2063 ");

            // Remove or change Line formating that could harm the Training process
            sParallelInput = sParallelInput.Replace("\n", "\u2063").Replace("\t", "\u2063").Replace("\r", "");

            // filter WhiteSpaces => Removing them
            if (filterOptions == BpeFilterOptions.WhiteSpaces) 
                sParallelInput = sParallelInput.Replace(" ", ""); // Removes the Whitespaces from Input

            // filter Letters => Removing them
            if (filterOptions == BpeFilterOptions.Letters && lLetters != null)
                foreach (var cItem in lLetters) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input
            
            // filter Lower letters => Removing them
            if (filterOptions == BpeFilterOptions.LowerLetters && lLowerLetters != null)
                foreach (var cItem in lLowerLetters) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input
            
            // filter Upper letters => Removing them
            if (filterOptions == BpeFilterOptions.Upperletters && lUpperLetters != null)
                foreach (var cItem in lUpperLetters) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input

            // filter Special letters => Removing them
            if (filterOptions == BpeFilterOptions.SpecialLetters && lSpecialLetters != null)
                foreach (var cItem in lSpecialLetters) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input

            // filter Numbers => Removing them
            if (filterOptions == BpeFilterOptions.Numbers && lNumbers != null)
                foreach (var cItem in lNumbers) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input

            // filter Punctuation => Removing it
            if (filterOptions == BpeFilterOptions.Punctuation && lPunctuation != null)
                foreach (var cItem in lPunctuation) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input

            // filter Symbols => Removing them
            if (filterOptions == BpeFilterOptions.Symbols && lSymbols != null)
                foreach (var cItem in lSymbols) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input

            // filter Maths => Removing it
            if (filterOptions == BpeFilterOptions.Math && lMath != null)
                foreach (var cItem in lMath) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input

            // filter Currency => Removing them
            if (filterOptions == BpeFilterOptions.Currency && lCurrency != null)
                foreach (var cItem in lCurrency) // Loops through each filterItem
                    sParallelInput = sParallelInput.Replace(cItem.ToString(), ""); // Removes the filterItem from Input

            // adds the filtered Input to the FilteredInputs list
            lFilteredInputs.Add(sParallelInput);
        }

        // returns the List of filtered Inputs
        return lFilteredInputs;
    }
    //
    /*\\\\\\\\\\\\\\ private Methods /////////////*/

    ///////////// protected Methods \\\\\\\\\\\\\\
    // Method to Tokenize a Text (Converting a List of Inputs to a List of Letters => using MergeOrder to Combiene the Tokens)
    /// <summary>
    /// Tokenizes Inputs, bringing them in a Token based format
    /// </summary>
    /// <param name="lInputLines">Data that should be Tokenized</param>
    /// <param name="filterOptions">Filter your Tokenizing Data, using the FilterOptions</param>
    /// <returns>Tokenized Data: From Words to Tokens</returns>
    protected List<List<List<string>>> TokenizeText(List<string> lInputLines, BpeFilterOptions filterOptions = BpeFilterOptions.None)
    {
        // checks for empty Inputs => throws new NullReferenceException
        if (lInputLines == null)
            throw new NullReferenceException();
        
        // Creates an Empty list for the 
        List<List<List<string>>> lllWordTokens = new List<List<List<string>>>();

        List<string> lFilteredInputLines = Filter(lInputLines, filterOptions);

        // Loops trough each individuall line of Input
        foreach (var sInputLineRaw in lFilteredInputLines)
        {
            // Variable for the current InputLine
            var sInputLine = sInputLineRaw;
            
            // list for the words inside the InputLine
            List<List<string>> lLineWords = new List<List<string>>();
            
            // loops trough each word in InputLine string
            foreach (var sInputWord in sInputLine.Split('\u2063', StringSplitOptions.RemoveEmptyEntries))
            {
                // List for each letter of the current InputWord
                List<string> lWordTokens = new List<string>();
                
                // loops trough each Letter in the current InputWord => adds it as string to the lWordTokens list
                foreach (var t in sInputWord)
                    lWordTokens.Add(t.ToString());

                // adds the Words Tokens to the List for the Line Tokens
                lLineWords.Add(lWordTokens);
            }
            
            // adds the Line of Words of Tokens to the List for the entire InputText
            lllWordTokens.Add(lLineWords);
        }

        // loops trough every Merge Rule to build up a Tokenized Text
        foreach (var tMergeRule in _mMerges.LMergeOrder)
        {
            // loops trough each Line of Input
            foreach (var lLineWords in lllWordTokens)
            {
                // loops trough each single word 
                for (int i = 0; i < lLineWords.Count; i++)
                {
                    // List containing each Letter / Token of a Word => if amount of Tokens / letters is below 2, breaks the loops iteration
                    var lWordTokens = lLineWords[i];
                    if (lWordTokens.Count < 2)
                        continue;

                    // List for the new order / combination of the lLineWords[i] Tokens
                    List<string> lNewWordTokens = new List<string>();

                    // loop for each single Letter / Token of the current Word
                    for (int j = 0; j < lWordTokens.Count; j++)
                    {
                        // checks if the combination of the letter i and the following letter forms the current tMergeRule => adds the combination to the newWordTokens and jumps j / adds the letter i to the newWordTokens 
                        if (j < lWordTokens.Count - 1 && lWordTokens[j] == tMergeRule.sLeftToken && lWordTokens[j+1] == tMergeRule.sRightToken)
                        {
                            lNewWordTokens.Add(tMergeRule.sCombinedToken);
                            j++;
                        }
                        else
                            lNewWordTokens.Add(lWordTokens[j]);
                    }
                    // Updates the WordTokens to the newWordTokens
                    lLineWords[i] = lNewWordTokens;
                }
            }
        }
        
        // returns the formed List of Lines of Words of Tokens
        return lllWordTokens;
    }
    //
    /*\\\\\\\\\\\\\\ protected Methods /////////////*/
}