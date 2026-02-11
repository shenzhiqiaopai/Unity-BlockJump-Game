using UnityEngine;

public class 改图 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Sprite picture;
    public Color color;
    public SpriteRenderer tupian;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tupian.sprite=picture;
        tupian.color=color;
    }
}
