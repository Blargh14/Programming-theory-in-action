using UnityEngine;

public class Square : Shape
{
    private bool active = false;
    private SpriteRenderer sprite;
    private Color lerpedColor;
    private float colorProgress = 0;

    protected override void Start()
    {
        base.Start();
        sprite = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (active)
        {
            if (colorProgress < 1)
            {
                lerpedColor = Color.Lerp(Color.white, Color.gray4, colorProgress);
                sprite.color = lerpedColor;
                colorProgress += Time.deltaTime;
            }
        } else if (colorProgress > 0)
        {
            lerpedColor = Color.Lerp(Color.white, Color.gray4, colorProgress);
            sprite.color = lerpedColor;
            colorProgress -= Time.deltaTime;
            if (colorProgress < 0) // not in the above if because I'm good with close enough gray but prefer perfect white.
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
            rb.mass = 5;
        } else
        {
            rb.mass = 1;
        }
    }
}
