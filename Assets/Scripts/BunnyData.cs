using System;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class BunnyData : MonoBehaviour
{
    public BunnyAI bunnyAI;
    public TMP_Text nameText;
    
    public Color furColor = Color.white;
    public Color eyeColor = Color.black;
    public Color blushColor = Color.pink;
    
    public Color bowColor = Color.purple;
    public bool bowEnabled;
    
    public Color chokerColor = Color.black;
    public Color chokerSpikeColor = Color.gray;
    public bool chokerEnabled;
    
    public Color eyelinerColor = Color.black;
    public bool eyelinerEnabled;
    
    public Color flowerOuterColor = Color.yellowNice;
    public Color flowerInnerColor = Color.saddleBrown;
    public bool flowerEnabled;
    
    public Color hornsColor = Color.red;
    public bool hornsEnabled;
    
    public Material blankMaterial;
    public Material blankMetalMaterial;
    public Renderer[] rabbitPieces = new Renderer[8]; //1-Blush 1, 2-Eyes 1, 3-Main 1, 4-Bow 1, 5-Choker 2, 6-Eyeliner 1, 7-Flower 2, 8-Horns 1
    
    public string Name = "";
    private string[] possibleNames = new[] {"Freddy", "Chica", "Bonnie", "Lovity", "Bunnity", "Alex", "Benda", "Bakudeku", "Dean", "Sam", "Graverobber", "Jack S.", "Leon", "Ada", "Daniela", "Bela", "Cassandra", "Tung", "Foot", "Toenail" };

    public float Happiness = 50;
    public float Saturation = 50;
    public float Hydration = 50;

    public bool isTest = false;
    
    void Start()
    {
        //load data
        if (String.IsNullOrEmpty(Name))
        {
            int rd = Random.Range(0, possibleNames.Length);
            Name = possibleNames[rd];
        }
        ApplyChanges();
    }

    // Update is called once per frame
    void Update()
    {
        if (isTest)
            return;
        nameText.text = Name;
    }

    public void ApplyChanges(BunnyData data)
    {
        foreach (var rabbitPiece in rabbitPieces)
        {
            foreach (var mat in rabbitPiece.materials)
            {
                Destroy(mat);
            }
        }
        
        var blushMat = new Material(blankMaterial);
        blushMat.color = data.blushColor;
        rabbitPieces[0].materials = new[] {blushMat, blushMat};
        var eyeMat = new Material(blankMaterial);
        eyeMat.color = data.eyeColor;
        rabbitPieces[1].materials = new[] {eyeMat, eyeMat};
        var mainMat = new Material(blankMaterial);
        mainMat.color = data.furColor;
        rabbitPieces[2].materials = new[] {mainMat};
        
        var bowMat = new Material(blankMaterial);
        bowMat.color = data.bowColor;
        rabbitPieces[3].materials = new[] {bowMat, bowMat, bowMat};
        rabbitPieces[3].gameObject.SetActive(data.bowEnabled);
        
        var chokeMat = new Material(blankMaterial);
        var chokeSpikeMat = new Material(blankMetalMaterial);
        chokeMat.color = data.chokerColor;
        chokeSpikeMat.color = data.chokerSpikeColor;
        rabbitPieces[4].materials = new[] {chokeSpikeMat, chokeMat};
        rabbitPieces[4].gameObject.SetActive(data.chokerEnabled);
        
        var eyelinerMat = new Material(blankMaterial);
        eyelinerMat.color = data.eyelinerColor;
        rabbitPieces[5].materials = new[] {eyelinerMat, eyelinerMat};
        rabbitPieces[5].gameObject.SetActive(data.eyelinerEnabled);
        
        var flowerMat = new Material(blankMaterial);
        var flowerInnerMat = new Material(blankMaterial);
        flowerMat.color = data.flowerOuterColor;
        flowerInnerMat.color = data.flowerInnerColor;
        rabbitPieces[6].materials = new[] {flowerInnerMat, flowerMat};
        rabbitPieces[6].gameObject.SetActive(data.flowerEnabled);
        
        var hornsMat = new Material(blankMaterial);
        hornsMat.color = data.hornsColor;
        rabbitPieces[7].materials = new[] {hornsMat, hornsMat};
        rabbitPieces[7].gameObject.SetActive(data.hornsEnabled);
    }
    public void ApplyChanges()
    {
        var blushMat = new Material(blankMaterial);
        blushMat.color = blushColor;
        rabbitPieces[0].materials = new[] {blushMat, blushMat};
        var eyeMat = new Material(blankMaterial);
        eyeMat.color = eyeColor;
        rabbitPieces[1].materials = new[] {eyeMat, eyeMat};
        var mainMat = new Material(blankMaterial);
        mainMat.color = furColor;
        rabbitPieces[2].materials = new[] {mainMat};
        
        var bowMat = new Material(blankMaterial);
        bowMat.color = bowColor;
        rabbitPieces[3].materials = new[] {bowMat, bowMat, bowMat};
        rabbitPieces[3].gameObject.SetActive(bowEnabled);
        
        var chokeMat = new Material(blankMaterial);
        var chokeSpikeMat = new Material(blankMetalMaterial);
        chokeMat.color = chokerColor;
        chokeSpikeMat.color = chokerSpikeColor;
        rabbitPieces[4].materials = new[] {chokeSpikeMat, chokeMat};
        rabbitPieces[4].gameObject.SetActive(chokerEnabled);
        
        var eyelinerMat = new Material(blankMaterial);
        eyelinerMat.color = eyelinerColor;
        rabbitPieces[5].materials = new[] {eyelinerMat, eyelinerMat};
        rabbitPieces[5].gameObject.SetActive(eyelinerEnabled);
        
        var flowerMat = new Material(blankMaterial);
        var flowerInnerMat = new Material(blankMaterial);
        flowerMat.color = flowerOuterColor;
        flowerInnerMat.color = flowerInnerColor;
        rabbitPieces[6].materials = new[] {flowerInnerMat, flowerMat};
        rabbitPieces[6].gameObject.SetActive(flowerEnabled);
        
        var hornsMat = new Material(blankMaterial);
        hornsMat.color = hornsColor;
        rabbitPieces[7].materials = new[] {hornsMat, hornsMat};
        rabbitPieces[7].gameObject.SetActive(hornsEnabled);
    }
}
