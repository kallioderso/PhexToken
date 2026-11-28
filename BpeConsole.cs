namespace PhexToken;

public class BpeConsole : BPE
{
    public BpeConsole()
        : base()
    {
    }

    public BpeConsole(string sDirecPath)
        : base((sDirecPath))
    {
    }
    
    // Method to Decode Text and Output it to Console
    public void Decode(List<string> sEingabe)
    {
        foreach (var sEncodedLine in sEingabe)
        {
            string sDecodedLineText = "";
            foreach (var lWord in sEncodedLine.Split('-'))
            {
                string sDecodedWordText = "";
                foreach (var sSingleToken in lWord.Split('+'))
                {
                    if (int.TryParse(sSingleToken, out int iToken))
                        sDecodedWordText += $"{mMerges.lMergeOrder[iToken].sCombinedToken}";
                }

                sDecodedLineText += $"{sDecodedWordText} ";
            }
            Console.WriteLine(sDecodedLineText);
        }
    }
    
    // Method to Encode Text and Outut it to Console
    public void Encode(List<string> sEingabe)
    {
        List<List<List<string>>> wortBestandteile = TokenizeText(sEingabe);
        
        foreach (var lWordElements in wortBestandteile)
        {
            string sNumbers = "";
            foreach (var teile in lWordElements)
            {
                foreach (var part in teile)
                    sNumbers += $"{TokenToId[part].ToString()}+";
                sNumbers += "-";
            }
            Console.WriteLine(sNumbers);
        }
    }
}