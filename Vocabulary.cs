using System.Text;

namespace PhexToken;

public class Vocabulary
{
    // Dictionarys containing the Vocabulary
    public Dictionary<int, string> IdToToken { get; set; }
    public Dictionary<string, int> TokenToId { get; set; }

    // String for the Vocabulary File
    private string sDirectoryPath { get; set; }
    public string sVocabularyPath { get; private set; }

    public Vocabulary()
    {
        // initialize all Variables
        IdToToken = new Dictionary<int, string>();
        TokenToId = new Dictionary<string, int>();
        sDirectoryPath = "";
        sVocabularyPath = "";
    }
    public Vocabulary(string sDirecPath)
        : this()
    {
        // set the Path and Load Vocabulary from File
        sDirectoryPath = sDirecPath;
        sVocabularyPath = $"{sDirecPath}/Vocabulary.txt";
        if(File.Exists(sVocabularyPath))
            LoadVocabulary();
    }
    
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
    
    private void LoadVocabulary()
    {
        // get all Lines from File
        string[] sVocabularyArray = File.ReadAllLines(sVocabularyPath, new UTF8Encoding());
        
        // loop through all Road lines
        foreach (var sVocabular in sVocabularyArray)
        {
            // remove the empty spaces and split the ID and Token from each other
            string[] sArrayFileLine = sVocabular.Replace(" ", "").Split('=', 2);
            
            // continue if the result from step above contains an ID and an Token
            if (sArrayFileLine.Length == 2 && int.TryParse(sArrayFileLine[0], out int iID))
            {
                // fill the both Dictionarys
                IdToToken[iID] = sArrayFileLine[1];
                TokenToId[sArrayFileLine[1]] = iID;
            }
        }
    }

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
    
    private void SaveVocabulary()
    {
        // check if directory exists => create if not
        if (!Directory.Exists(sDirectoryPath))
            Directory.CreateDirectory(sDirectoryPath);
        
        // create streamriter to write all lines
        StreamWriter swStream = new StreamWriter(File.Open(sVocabularyPath, FileMode.Create));
        
        // write each element in Dictionary IdToToken
        foreach (var tIdToken in IdToToken)
        {
            swStream.WriteLine($"{tIdToken.Key} = {tIdToken.Value}");
        }
        
        // close the streamwriter
        swStream.Close();
    }
}