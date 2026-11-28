namespace PhexToken;

public class BpeFile : BPE
{
    private string sDirectoryPath;
    private string sFilePath;

    public BpeFile()
        : base()
    {
    }
    
    public BpeFile(string sDirecPath)
        : base(sDirecPath)
    {
        sDirectoryPath = sDirecPath.Replace('\\', '/');
    }
    
    // Method to Decode Text and Output it to a File
    public void Decode(List<string> lInputLines)
    {
        if (!Directory.Exists(sDirectoryPath))
            Directory.CreateDirectory(sDirectoryPath);
        
        StreamWriter swStream = new StreamWriter(File.Open($"{sDirectoryPath}/Decode.txt", FileMode.Create));
        foreach (var sEncodedLine in lInputLines)
        {
            string sDecodedLineText = "";
            foreach (var lWord in sEncodedLine.Split('-'))
            {
                string sDecodedWordText = "";
                foreach (var sSingleToken in lWord.Split('+'))
                {
                    if (int.TryParse(sSingleToken, out int iToken) && iToken < mMerges.lMergeOrder.Count && iToken >= 0)
                        sDecodedWordText += $"{mMerges.lMergeOrder[iToken].sCombinedToken}";
                }

                sDecodedLineText += $"{sDecodedWordText} ";
            }
            swStream.WriteLine(sDecodedLineText);
        }
        swStream.Close();
    }

    // Method to Encode Text and Output it to a File
    public void Encode(List<string> lInputLines)
    {
        // List for the Entire Tokenized InputLines (using TokenizeText())
        List<List<List<string>>> lTokenizedLines = base.TokenizeText(lInputLines);

        // checks if the set directory does not exist => creates it
        if (!Directory.Exists(sDirectoryPath))
            Directory.CreateDirectory(sDirectoryPath);
        
        // creates a StreamWriter for the OutputFile of the Encoding Process 
        StreamWriter swStream = new StreamWriter(File.Open($"{sDirectoryPath}/Encode.txt", FileMode.Create));
        
        // loops trough each single Line of the Inputs
        foreach (var lTokenizedLine in lTokenizedLines)
        {
            // string for a Encoded Line of the InputLines
            string sFileLine = "";
            
            // loops trough each single Word of the Line
            foreach (var lTokenizedWord in lTokenizedLine)
            {
                // loops trough each single Token of the Word => adds it to sFileLine => ends Word with a - at the end
                foreach (var sToken in lTokenizedWord)
                    sFileLine += $"{TokenToId[sToken]}+";
                sFileLine += $"-";
            }
            
            // Write Line into the stream
            swStream.WriteLine(sFileLine);
        }
        
        // closes Streamwriter
        swStream.Close();
    }
}