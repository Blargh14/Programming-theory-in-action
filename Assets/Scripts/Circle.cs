using UnityEngine;

public class Circle : Shape
{
    private bool active = false;
    private SpriteRenderer sprite;
    private Color lerpedColor = Color.white;
    private float colorProgress = 0;
    private Color currentColor;
    private Color newColor;
    private Color[] colors;
    private int colorIndex;

    protected override void Start()
    {
        base.Start();
        sprite = GetComponent<SpriteRenderer>();
        colors = new Color[3];
        colors[0] = Color.red;
        colors[1] = Color.green;
        colors[2] = Color.blue;
    }
    void Update()
    {
        if (active)
        {
            if (colorProgress > 1)
            {
                colorProgress = 1;
                lerpedColor = Color.Lerp(currentColor, newColor, colorProgress);
                currentColor = newColor;
                sprite.color = lerpedColor;
                colorIndex += UnityEngine.Random.Range(1,3);
                colorIndex %= 3;
                newColor = colors[colorIndex];
                colorProgress = 0;
                return;
            }
            lerpedColor = Color.Lerp(currentColor, newColor, colorProgress);
            sprite.color = lerpedColor;
            colorProgress += Time.deltaTime;
        } else if (colorProgress > 0)
        {
            lerpedColor = Color.Lerp(newColor, currentColor, colorProgress);
            sprite.color = lerpedColor;
            colorProgress -= Time.deltaTime;
            if (colorProgress < 0)
            {
                colorProgress = 0;
            }
        }

    }
    public override void ToggleActive()
    {
        active = !active;
        if (active)
        {
            colorIndex = UnityEngine.Random.Range(0,3);
            currentColor = lerpedColor;
            newColor = colors[colorIndex];
            colorProgress = 0;
        } else {
            currentColor = lerpedColor;
            newColor = Color.white;
            colorProgress = 1;
        }
    }
}
