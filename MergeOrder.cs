using System.Text;

namespace PhexToken;

public class MergeOrder
{
    // list for the entire MergeOrder
    public List<(string sLeftToken, string sRightToken, string sCombinedToken)> lMergeOrder;
    
    // Vocabulary for all the MergeOrders
    public Vocabulary vTokenVocabulary { get; set; }

    // string for the Path of the MergeOrder
    private string sDirectoryPath { get; set; }
    public string sMergeOrderPath { get; private set; }
    
    ///////////// Constructor \\\\\\\\\\\\\
    //
    /// <summary>
    /// Create MergeOrder
    /// </summary>
    public MergeOrder()
    {
        lMergeOrder = new List<(string sLeftToken, string sRightToken, string sCombinedToken)>();
        sMergeOrderPath = "";
        vTokenVocabulary = new Vocabulary();
    }
    /// <summary>
    /// Load MergeOrder
    /// </summary>
    /// <param name="sDirecPath">Path of the pretrained MergeOrder</param>
    public MergeOrder(string sDirecPath)
        : this()
    {
        sDirectoryPath = sDirecPath.Replace('\\', '/');
        sMergeOrderPath = $"{sDirectoryPath}/MergeOrder.txt";
        vTokenVocabulary = new Vocabulary(sDirectoryPath);
        if(File.Exists(sMergeOrderPath))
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
            vTokenVocabulary.TrySaveVocabulary();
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
        string[] sVocabularyArray = File.ReadAllLines(sMergeOrderPath, new UTF8Encoding());
        
        // get the IdToToken Dictionary to Decode all the MergeOrders
        Dictionary<int, string> IdToToken = vTokenVocabulary.IdToToken;
        
        // loop through all Road lines
        foreach (var sVocabular in sVocabularyArray)
        {
            // remove the empty spaces and split the ID and Token from each other
            string[] sArrayFileLine = sVocabular.Split(';');
            
            // continue if the result from step above contains an ID and an Token
            if (sArrayFileLine.Length == 3 && (int.TryParse(sArrayFileLine[0], out int iLeft) && int.TryParse(sArrayFileLine[1], out int iRight) && int.TryParse(sArrayFileLine[2], out int iNewToken)))
            {
                if (!(IdToToken.ContainsKey(iLeft) && IdToToken.ContainsKey(iRight) &&
                      IdToToken.ContainsKey(iNewToken)))
                    throw new Exception("Vocabulary isn't matching MergeOrder");
                // fill the both Dictionarys
                lMergeOrder.Add((IdToToken[iLeft], IdToToken[iRight], IdToToken[iNewToken]));
            }
        }
    }
    
    private void SaveMergeOrder()
    {
        // check if directory exists => create if not
        if (!Directory.Exists(sDirectoryPath))
            Directory.CreateDirectory(sDirectoryPath);
        
        // create streamriter to write all lines
        StreamWriter swStream = new StreamWriter(File.Open(sMergeOrderPath, FileMode.Create));
        
        // get the TokenToId Dictionary to Encode all the MergeOrders
        Dictionary<string, int> TokenToId = vTokenVocabulary.TokenToId;
        
        // write each element in MergeOrder List
        foreach (var tMergeGuide in lMergeOrder)
        {
            swStream.WriteLine($"{TokenToId[tMergeGuide.sLeftToken]};{TokenToId[tMergeGuide.sRightToken]};{TokenToId[tMergeGuide.sCombinedToken]}");
        }
        
        // close the streamwriter
        swStream.Close();
    }
    //
    /*\\\\\\\\\\\\\\ private Methods /////////////*/
}