using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pheromones : MonoBehaviour
{
    public float strength = 1;
    public float decay = 0.005f;
    public float decayTime = 0.01f;
    // Type 0: Home Markers, Type 1: Food Markers
    public int type = 0;
    
    private SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update() {
        if (strength < decayTime) {
            Destroy(gameObject);
        } else {
            strength *= 1 - decay;
            Color currentColor = spriteRenderer.color;
            spriteRenderer.color = new Color(currentColor.r, currentColor.g, currentColor.b, strength);
        }
    }
}
