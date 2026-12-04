using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;


public class FontManager : MonoBehaviour
{
    private Dictionary<string, TMP_FontAsset> fonts;
    public TextAsset storycsv;
    public TextMeshProUGUI textSpeakerUp;
    public TextMeshProUGUI textSpeakerDown;
    public TMP_FontAsset Century;
    public TMP_FontAsset Amandine; 
    public TMP_FontAsset Aquifer;
    public TMP_FontAsset Chinese_Ruler; 
    public TMP_FontAsset ChineseShangai;
    public TMP_FontAsset Frenchpress;
    public TMP_FontAsset Germany;
    public TMP_FontAsset TypeWriter;
    public TMP_FontAsset ManicGermanic;
    public TMP_FontAsset MetalGothic;
    public TMP_FontAsset OldNewspaperTypes;
    public TMP_FontAsset RomanAntique;
    public TMP_FontAsset STNizhegorodsky;
    public TMP_FontAsset TheGardenofLights;
    public TMP_FontAsset VictoriaTypewriter;
    public TMP_FontAsset Viking;
    string wantedFontUp;
    string wantedFontDown;
    string[,] storyGrid;
    public StoryManager storyManager;
    // Start is called before the first frame update
    void Start()
    {
        storyGrid = CSVReader.SplitCsvGrid(storycsv.text);
        //print(storyGrid.GetLength(0) + " " + storyGrid.GetLength(1));

        fonts = new Dictionary<string, TMP_FontAsset>()
    {
        { "Century", Century },
        { "Amandine", Amandine },
        { "Aquifer", Aquifer },
        { "Chinese_Ruler", Chinese_Ruler },
        { "ChineseShangai", ChineseShangai },
        { "Frenchpress", Frenchpress },
        { "Germany", Germany },
        { "TypeWriter", TypeWriter },
        { "ManicGermanic", ManicGermanic },
        { "MetalGothic", MetalGothic },
        { "OldNewspaperTypes", OldNewspaperTypes },
        { "RomanAntique", RomanAntique },
        { "STNizhegorodsky", STNizhegorodsky },
        { "TheGardenofLights", TheGardenofLights },
        { "VictoriaTypewriter", VictoriaTypewriter },
        { "Viking", Viking }
    };

    }


    void Update()
    {
        

    }

    public void GivingTextFont(int randomStory)
    {
        wantedFontUp = storyGrid[6, randomStory];
        wantedFontDown = storyGrid[11, randomStory];
        textSpeakerUp.font = fonts[wantedFontUp];
        textSpeakerDown.font = fonts[wantedFontDown];
    }

       
}
