using System.Text;

namespace PhexToken;

public class MergeOrder
{
    // list for the entire MergeOrder
    public readonly List<(string sLeftToken, string sRightToken, string sCombinedToken)> LMergeOrder;
    
    // Vocabulary for all the MergeOrders
    public Vocabulary VTokenVocabulary { get; set; }

    // string for the Path of the MergeOrder
    private string SDirectoryPath { get; set; }
    private string SMergeOrderPath { get; set; }
    
    ///////////// Constructor \\\\\\\\\\\\\
    //
    /// <summary>
    /// Create MergeOrder
    /// </summary>
    public MergeOrder()
    {
        LMergeOrder = new List<(string sLeftToken, string sRightToken, string sCombinedToken)>();
        SMergeOrderPath = "";
        VTokenVocabulary = new Vocabulary();
    }
    /// <summary>
    /// Load MergeOrder
    /// </summary>
    /// <param name="sDirecPath">Path of the pretrained MergeOrder</param>
    public MergeOrder(string sDirecPath)
        : this()
    {
        SDirectoryPath = sDirecPath.Replace('\\', '/');
        SMergeOrderPath = $"{SDirectoryPath}/MergeOrder.txt";
        VTokenVocabulary = new Vocabulary(SDirectoryPath);
        if(File.Exists(SMergeOrderPath))
            LoadMergeOrder();
    }
    //
    /*\\\\\\\\\\\\\\ Constructor /////////////*/
    
    ///////////// public access to Load() \\\\\\\\\\\\\\
    //
    /// <summary>
    /// Try to load the MergeOrder Rules from file
    /// </summary>
    /// <returns>success status of the try to load</returns>
    public bool TryLoadMergeOrder()
    {
        // try-catch to prevent tokenizer from crashing
        try
        {
            // wait for LoadMergeOrder to execute correctly => return true
            LoadMergeOrder();
            return true;
        }
        catch (Exception e)
        {
            // catch the exception, output it => return false
            Console.WriteLine(e);
            return false;
        }
    }
    //
    /*\\\\\\\\\\\\\\ public access to Load() /////////////*/
    
    ///////////// public access to Save() \\\\\\\\\\\\\\
    //
    /// <summary>
    /// Try to save the MergeOrders Rules inside a file
    /// </summary>
    /// <returns>success status of the try to save</returns>
    public bool TrySaveMergeOrder()
    {
        // try-catch to prevent tokenizer from crashing
        try
        {
            // wait for Tokenizers SaveVocabulary and this SaveMergeOrder to execute correctly => return true
            VTokenVocabulary.TrySaveVocabulary();
            SaveMergeOrder();
            return true;
        }
        catch (Exception e)
        {
            // catch the exception, output it => return false
            Console.WriteLine(e);
            return false;
        }
    }
    //
    /*\\\\\\\\\\\\\\ public access to Save() /////////////*/
    
    ///////////// private Methods \\\\\\\\\\\\\\
    //
    private void LoadMergeOrder()
    {
        // get all Lines from File
        string[] sVocabularyArray = File.ReadAllLines(SMergeOrderPath, new UTF8Encoding());
        
        // get the IdToToken Dictionary to Decode all the MergeOrders
        Dictionary<int, string> idToToken = VTokenVocabulary.IdToToken;
        
        // loop through all Road lines
        foreach (var sVocabular in sVocabularyArray)
        {
            // remove the empty spaces and split the ID and Token from each other
            string[] sArrayFileLine = sVocabular.Split(';');
            
            // continue if the result from step above contains an ID and a Token
            if (sArrayFileLine.Length == 3 && (int.TryParse(sArrayFileLine[0], out int iLeft) && int.TryParse(sArrayFileLine[1], out int iRight) && int.TryParse(sArrayFileLine[2], out int iNewToken)))
            {
                if (!(idToToken.ContainsKey(iLeft) && idToToken.ContainsKey(iRight) &&
                      idToToken.ContainsKey(iNewToken)))
                    throw new Exception("Vocabulary isn't matching MergeOrder");
                // fill the both Dictionarys
                LMergeOrder.Add((idToToken[iLeft], idToToken[iRight], idToToken[iNewToken]));
            }
        }
    }
    
    private void SaveMergeOrder()
    {
        // check if directory exists => create if not
        if (!Directory.Exists(SDirectoryPath))
            Directory.CreateDirectory(SDirectoryPath);
        
        // create streamriter to write all lines
        StreamWriter swStream = new StreamWriter(File.Open(SMergeOrderPath, FileMode.Create));
        
        // get the TokenToId Dictionary to Encode all the MergeOrders
        Dictionary<string, int> tokenToId = VTokenVocabulary.TokenToId;
        
        // write each element in MergeOrder List
        foreach (var tMergeGuide in LMergeOrder)
        {
            swStream.WriteLine($"{tokenToId[tMergeGuide.sLeftToken]};{tokenToId[tMergeGuide.sRightToken]};{tokenToId[tMergeGuide.sCombinedToken]}");
        }
        
        // close the streamwriter
        swStream.Close();
    }
    //
    /*\\\\\\\\\\\\\\ private Methods /////////////*/
}