using UnityEngine;

public class BlockGenerator : MonoBehaviour
{
    public GameObject blockPrefab;
    public int rows = 5;
    public int columns = 8;
    public float spacing = 0.1f;

    void Start()
    {
        GenerateBlocks();
    }

    void GenerateBlocks()
    {
        // Chegaralarni topish (tag orqali)
        float leftLimit = GameObject.FindGameObjectWithTag("LeftWall").transform.position.x;
        float rightLimit = GameObject.FindGameObjectWithTag("RightWall").transform.position.x;

        float blockWidth = blockPrefab.GetComponent<SpriteRenderer>().bounds.size.x;

        // Bloklar o‘rtasidagi masofa + bo‘yi
        float totalBlockWidth = blockWidth + spacing;

        // Boshlanish nuqtasi (chegaralardan chiqmaydigan qilib)
        float startX = leftLimit + blockWidth / 2f;
        float endX   = rightLimit - blockWidth / 2f;

        int maxCols = Mathf.FloorToInt((endX - startX) / totalBlockWidth);

        if (maxCols < columns)
            columns = maxCols;

        Vector2 startPos = new Vector2(startX, 3f);

        // Bloklarni yaratish
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Vector2 pos = new Vector2(startPos.x + col * totalBlockWidth,
                                          startPos.y - row * (0.5f + spacing));

                var block = Instantiate(blockPrefab, pos, Quaternion.identity);

                SpriteRenderer sr = block.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.color = Random.ColorHSV(0f, 1f, 0.8f, 1f, 0.8f, 1f);
            }
        }
    }
}
