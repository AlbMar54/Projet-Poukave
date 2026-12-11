using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; //pas oublier à importer  avec les UI

public class SpriteChanger : MonoBehaviour
{
    // Start is called before the first frame update
    public List<Sprite> SpritesList;
    int randomSprite;
    Image image;
    public SoundManager soundManager;
    public bool StalineTrueOrFalse;
    void Start()
    {
        image = GetComponent<Image>();

    }

    // Update is called once per frame
    void Update()
    {
    }

    public void ChangeSprite()
    {
        randomSprite = UnityEngine.Random.Range(1, SpritesList.Count);
        image.sprite = SpritesList[randomSprite];
        if (randomSprite == 2 & StalineTrueOrFalse == true) //vérifie si c'est Staline et il lui fait un bisou
        {
            soundManager.PlaySound("kiss");
        }

       Invoke("BaseSprite", 1);
    }

    private void BaseSprite()
    {
        image.sprite = SpritesList[0];
    }


}
        
      