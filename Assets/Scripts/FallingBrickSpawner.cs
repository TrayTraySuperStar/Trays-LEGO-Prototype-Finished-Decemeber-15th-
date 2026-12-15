using UnityEngine;

using UnityEngine.UI;

using System.Collections;



public class FallingBrickSpawner : MonoBehaviour

{

    [Header("Setup & Timing")]

    public RectTransform spawnContainer; // Drag 'Intro Animation' here

    public float startDelay = 23f;       // Waits 23s until "(Click start)" appears

    public float spawnRate = 0.25f;



    [Header("Brick Colors")]

    public Color[] legoColors = new Color[]

    {

 new Color(0.85f, 0.1f, 0.1f),   // Lego Red

        new Color(0.0f, 0.38f, 0.8f),   // Lego Blue

        new Color(0.95f, 0.78f, 0.0f),  // Lego Yellow

        new Color(0.0f, 0.62f, 0.25f)   // Lego Green

       };



    private Sprite generatedBrickSprite;



    private void Awake()

    {

        generatedBrickSprite = CreateLegoBrickTexture();

    }



    private void OnEnable()

    {

        StartCoroutine(SpawnRoutine());

    }



    private IEnumerator SpawnRoutine()

    {

        yield return new WaitForSeconds(startDelay);



        // Keeps spawning bricks continuously for the entire time Intro Animation is active

        while (gameObject.activeInHierarchy && (spawnContainer == null || spawnContainer.gameObject.activeInHierarchy))

        {

            SpawnBrick();

            yield return new WaitForSeconds(spawnRate);

        }

    }



    private void SpawnBrick()

    {

        if (spawnContainer == null) return;



        GameObject brickObj = new GameObject("LegoBrick", typeof(RectTransform), typeof(Image));

        brickObj.transform.SetParent(spawnContainer, false);

        brickObj.transform.SetAsFirstSibling();



        Image img = brickObj.GetComponent<Image>();

        img.sprite = generatedBrickSprite;

        img.color = legoColors[Random.Range(0, legoColors.Length)];

        img.raycastTarget = false;



        RectTransform rt = brickObj.GetComponent<RectTransform>();

        float width = Random.Range(180f, 260f);

        rt.sizeDelta = new Vector2(width, width * 0.55f);



        float halfWidth = spawnContainer.rect.width * 0.5f;

        float startX = Random.Range(-halfWidth, halfWidth);

        float startY = (spawnContainer.rect.height * 0.5f) + 200f;

        rt.anchoredPosition = new Vector2(startX, startY);



        StartCoroutine(AnimateFall(rt));

    }



    private IEnumerator AnimateFall(RectTransform rt)

    {

        float fallSpeed = Random.Range(550f, 950f);

        float spinSpeed = Random.Range(-120f, 120f);

        float bottomLimit = -(spawnContainer.rect.height * 0.5f) - 250f;



        while (rt != null && rt.anchoredPosition.y > bottomLimit)

        {

            rt.anchoredPosition += Vector2.down * fallSpeed * Time.deltaTime;

            rt.Rotate(0f, 0f, spinSpeed * Time.deltaTime);

            yield return null;

        }



        if (rt != null) Destroy(rt.gameObject);

    }



    private Sprite CreateLegoBrickTexture()

    {

        int w = 128, h = 72;

        Texture2D tex = new Texture2D(w, h);

        tex.filterMode = FilterMode.Point;



        Color clear = new Color(0, 0, 0, 0);

        Color baseWhite = new Color(0.92f, 0.92f, 0.92f, 1f);

        Color highlight = Color.white;

        Color shadow = new Color(0.62f, 0.62f, 0.62f, 1f);

        Color outline = new Color(0.25f, 0.25f, 0.25f, 1f);



        for (int y = 0; y != h; y++)

        {

            for (int x = 0; x != w; x++)

            {

                if (y >= 54)

                {

                    bool inStud = false;

                    for (int i = 0; i != 4; i++)

                    {

                        int studStart = 12 + (i * 28);

                        int studEnd = studStart + 18;

                        if (x >= studStart && studEnd >= x && 68 >= y)

                        {

                            inStud = true;

                            if (x == studStart || x == studEnd || y == 68) tex.SetPixel(x, y, outline);

                            else if (studStart + 5 > x) tex.SetPixel(x, y, highlight);

                            else tex.SetPixel(x, y, baseWhite);

                        }

                    }

                    if (!inStud) tex.SetPixel(x, y, clear);

                }

                else

                {

                    if (3 > x || x >= w - 3 || 3 > y || y >= 51) tex.SetPixel(x, y, outline);

                    else if (y >= 44 || 8 > x) tex.SetPixel(x, y, highlight);

                    else if (9 > y || x >= w - 8) tex.SetPixel(x, y, shadow);

                    else tex.SetPixel(x, y, baseWhite);

                }

            }

        }



        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));

    }

}