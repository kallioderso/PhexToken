using System.Text;

namespace PhexToken;

public class Vocabulary
{
    // Dictionarys containing the Vocabulary
    public Dictionary<int, string> IdToToken { get; set; }
    public Dictionary<string, int> TokenToId { get; set; }

    // String for the Vocabulary File
    private string SDirectoryPath { get; set; }
    private string SVocabularyPath { get; set; }

    ///////////// Constructor \\\\\\\\\\\\\
    //
    /// <summary>
    /// Create Vocabulary
    /// </summary>
    public Vocabulary()
    {
        // initialize all Variables
        IdToToken = new Dictionary<int, string>();
        TokenToId = new Dictionary<string, int>();
        SDirectoryPath = "";
        SVocabularyPath = "";
    }
    /// <summary>
    /// Load Vocabulary
    /// </summary>
    /// <param name="sDirecPath">Path of the Pretrained Vocabulary</param>
    public Vocabulary(string sDirecPath)
        : this()
    {
        // set the Path and Load Vocabulary from File
        SDirectoryPath = sDirecPath;
        SVocabularyPath = $"{sDirecPath}/Vocabulary.txt";
        if(File.Exists(SVocabularyPath))
            LoadVocabulary();
    }
    //
    /*\\\\\\\\\\\\\\ Constructor /////////////*/
    
    ///////////// public access to Load() \\\\\\\\\\\\\\
    //
    /// <summary>
    /// Try to load the Vocabulary from file
    /// </summary>
    /// <returns>success status of the try to load</returns>
    public bool TryLoadVocabulary()
    {
        // try-catch to prevent tokenizer from crashing
        try
        {
            // wait for LoadVocabulary to execute correctly => return true
            LoadVocabulary();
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
    public bool TrySaveVocabulary()
    {
        // try-catch to prevent tokenizer from crashing
        try
        {
            // wait for SaveVocabulary to execute correctly => return true
            SaveVocabulary();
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
    private void LoadVocabulary()
    {
        // get all Lines from File
        string[] sVocabularyArray = File.ReadAllLines(SVocabularyPath, new UTF8Encoding());
        
        // loop through all Road lines
        foreach (var sVocabular in sVocabularyArray)
        {
            // remove the empty spaces and split the ID and Token from each other
            string[] sArrayFileLine = sVocabular.Split('=', 2);
            
            // continue if the result from step above contains an ID and a Token
            if (sArrayFileLine.Length == 2 && int.TryParse(sArrayFileLine[0], out int iId))
            {
                // fill the both Dictionarys
                IdToToken[iId] = sArrayFileLine[1];
                TokenToId[sArrayFileLine[1]] = iId;
            }
        }
    }
    
    private void SaveVocabulary()
    {
        // check if directory exists => create if not
        if (!Directory.Exists(SDirectoryPath))
            Directory.CreateDirectory(SDirectoryPath);
        
        // create streamriter to write all lines
        StreamWriter swStream = new StreamWriter(File.Open(SVocabularyPath, FileMode.Create));
        
        // write each element in Dictionary IdToToken
        foreach (var tIdToken in IdToToken)
        {
            swStream.WriteLine($"{tIdToken.Key}={tIdToken.Value}");
        }
        
        // close the streamwriter
        swStream.Close();
    }
    //
    /*\\\\\\\\\\\\\\ private Methods /////////////*/
}