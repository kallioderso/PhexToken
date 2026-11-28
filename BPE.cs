namespace PhexToken;

public class BPE
{
    protected MergeOrder mMerges;
    protected Dictionary<int, string> IdToToken;
    protected Dictionary<string, int> TokenToId;

    public BPE()
    {
        mMerges = new MergeOrder();
        IdToToken = mMerges.vTokenVocabulary.IdToToken;
        TokenToId = mMerges.vTokenVocabulary.TokenToId;
    }
    public BPE(string sDirectoryPath)
    {
        mMerges = new MergeOrder(sDirectoryPath);
        IdToToken = mMerges.vTokenVocabulary.IdToToken;
        TokenToId = mMerges.vTokenVocabulary.TokenToId;
    }
    
    public void Train(List<string> lInputLines, int iMaxTokens = 500000)
    {
        // Dictionarys for each words Letters and Frequenzys
        Dictionary<string, int> dWordFrequenzys = new Dictionary<string, int>();
        Dictionary<string, List<string>> dWordElements = new Dictionary<string, List<string>>();
        
        // loops trough every Line in lInputLines to get each Words patter and Frequenzys
        foreach (var sInputLine in lInputLines)
        {
            // loops trough all Words in each sInputLine
            foreach (var sInputWord in sInputLine.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                // checks for InputWord in dWordFrequenzys => sets it to 0 if not => increases by 1
                dWordFrequenzys[sInputWord] = dWordFrequenzys.TryGetValue(sInputWord, out int iFrequenz) ? iFrequenz+1 : 1;

                // checks if the current Word got wasn't yet split in its letters
                if (!dWordElements.ContainsKey(sInputWord))
                {
                    // List of strings for each letter of a Word
                    List<string> lWordLetters = new List<string>();
                    
                    // loops trough each letter of the word
                    for (int i = 0; i < sInputWord.Length; i++)
                    {
                        // turns letter back into string format
                        string sChar = sInputWord[i].ToString();
                        
                        // checks for a new Letter as Token => adds it to Both Dictionarys
                        if (!TokenToId.ContainsKey(sChar))
                        {
                            TokenToId[sChar] = TokenToId.Count+1;
                            IdToToken[IdToToken.Count+1] = sChar;
                        }
                        
                        // adds Letter to the letter List
                        lWordLetters.Add(sInputWord[i].ToString());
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

            // checks if the new found top Token Combination is already Existing
            bool bVokabExists = false;
            for(int i = 0; i < mMerges.lMergeOrder.Count; i++)
                if (mMerges.lMergeOrder[i].sCombinedToken == sNewVocabulary && mMerges.lMergeOrder[i].sLeftToken == tNewFoundCombination.Key.Item1 && mMerges.lMergeOrder[i].sRightToken == tNewFoundCombination.Key.Item2)
                    bVokabExists = true;
            
            // checks the result of the check above
            if (!bVokabExists && !TokenToId.ContainsKey(sNewVocabulary))
            {
                // Updates MergeOrder and both Dictionary with the new Vocabulary / MergeRule
                mMerges.lMergeOrder.Add((tNewFoundCombination.Key.Item1, tNewFoundCombination.Key.Item2, sNewVocabulary));
                TokenToId[sNewVocabulary] = TokenToId.Count + 1;
                IdToToken[IdToToken.Count + 1] = sNewVocabulary;
                
                // Ouputs Console Information towards the new MergeRule
                Console.WriteLine($"> {mMerges.lMergeOrder.Count} => {sNewVocabulary} : {tNewFoundCombination.Key} : {tNewFoundCombination.Value}");
            }
        }
        // Outputs the total Amount of all MergeRules created => Saves them trough mMerges
        Console.WriteLine($"\nAnzahl: {mMerges.lMergeOrder.Count}");
        mMerges.TrySaveMergeOrder();
    }

    // public acces to LEncode()
    public List<int> Encode(List<string> sInputs) => LEncode(sInputs);

    // Method to Encode a List of strings to a List of ints
    private List<int> LEncode(List<string> sInputs)
    {
        // List containing more Lists until reaching individual Tokens / Letters => gain by TokenizeText() + List for the Encoded Tokens
        List<List<List<string>>> lllTokens = TokenizeText(sInputs);
        List<int> lEncodedTokens = new List<int>();
        
        // looping trough each part of lllTokens to loop each individual Token => Converting it to its ID
        foreach (var llTokens in lllTokens)
            foreach (var lTokens in llTokens)
                foreach (var sToken in lTokens)
                    lEncodedTokens.Add(TokenToId[sToken]);
        return lEncodedTokens;
    }

    // public acces to LDecode()
    public List<string> Decode(List<int> lIDs) => LDecode(lIDs);

    // Method to Decode a List of ints to a List of strings
    private List<string> LDecode(List<int> lIDs)
    {
        // list for the decoded Tokens
        List<string> lDecodedTokens = new List<string>();

        // loops trough the entire IDs list and converts it into the specific Token
        foreach (var iID in lIDs)
            lDecodedTokens.Add(IdToToken[iID]);
        return lDecodedTokens;
    }

    // Method to Tokenize a Text (Converting a List of Inputs to a List of Letters => using MergeOrder to Combiene the Tokens)
    protected List<List<List<string>>> TokenizeText(List<string> lInputLines)
    {
        // Creates a Empty list for the 
        List<List<List<string>>> lllWordTokens = new List<List<List<string>>>();

        // Loops trough each individuall line of Input
        foreach (var sInputLine in lInputLines)
        {
            // list for the words inside the InputLine
            List<List<string>> lLineWords = new List<List<string>>();
            
            // loops trough each word in InputLine string
            foreach (var sInputWord in sInputLine.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                // List for each letter of the current InputWord
                List<string> lWordTokens = new List<string>();
                
                // loops trough each Letter in the current InputWord => adds it as string to the lWordTokens list
                for (int i = 0; i < sInputWord.Length; i++)
                    lWordTokens.Add(sInputWord[i].ToString());

                // adds the Words Tokens to the List for the Line Tokens
                lLineWords.Add(lWordTokens);
            }
            
            // adds the Line of Words of Tokens to the List for the entire InputText
            lllWordTokens.Add(lLineWords);
        }

        // loops trough every Merge Rule to build up a Tokenized Text
        foreach (var tMergeRule in mMerges.lMergeOrder)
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
}