using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

public class Scrolling : MonoBehaviour
{
    [Header("Map")]
    [SerializeField] private Sprite carpet;
    [SerializeField] private int tilemapWidth = 40;
    [SerializeField] private int tilemapHeight = 16;
    [SerializeField] private Grid grid;

    [Header("Tilemaps")]
    [SerializeField] private Tilemap chunkPrefab;
    [SerializeField] private Tilemap tilemapStartzone;
    [SerializeField] private Tilemap prefebTilemapHindernisse;
    [SerializeField] private Tilemap[] biomTilemapArray;


    [Header("Scrolling")]
    [SerializeField] private float scrollSpeed = 1f;

    [Header("Tile")]
    [SerializeField] private float tileWidth = 1f;

    [Header("Hindernisse")]
    [SerializeField] private GameObject[] HindernisPrefebs;

    private Tilemap tilemapA;
    private Tilemap tilemapB;
    private Tilemap tilemapHindernisseA;
    private Tilemap tilemapHindernisseB;
    private Tile carpetTile;

    private float chunkWidth;

    private int xMin;
    private int yMin;

    private class BiomActivMap
    {
        public Tilemap Biom;
        public bool Active;

        public BiomActivMap(Tilemap biom, bool active)
        {
            Biom = biom;
            Active = active;
        }
    }


    private List<BiomActivMap> biom_list = new List<BiomActivMap>();


    private void Awake()
    {
        tilemapA = Instantiate(chunkPrefab, grid.transform);
        tilemapB = Instantiate(chunkPrefab, grid.transform);
        tilemapHindernisseA = Instantiate(prefebTilemapHindernisse, grid.transform);
        tilemapHindernisseB = Instantiate(prefebTilemapHindernisse, grid.transform);


        carpetTile = ScriptableObject.CreateInstance<Tile>();
        carpetTile.sprite = carpet;

        chunkWidth = tilemapWidth * tileWidth;
        xMin = -tilemapWidth / 2;
        yMin = -tilemapHeight / 2;

        foreach(Tilemap tilemap in biomTilemapArray)
        {
            BiomActivMap biom_Activ_Map = new BiomActivMap(tilemap, false);
            biom_list.Add(biom_Activ_Map);
        }
    }


    private void Start()
    {
        GenerateChunk(tilemapA);
        GenerateChunk(tilemapB);
        GenerateHindernisse(tilemapHindernisseA);
        GenerateHindernisse(tilemapHindernisseB);

        nextBiom();
        tilemapB.transform.localPosition = Vector3.right * chunkWidth;
        tilemapHindernisseA.transform.localPosition = Vector3.right * chunkWidth;
        tilemapHindernisseB.transform.localPosition = Vector3.right * 2 * chunkWidth;
    }


    private void Update()
    {
        float movement = scrollSpeed * Time.deltaTime;

        tilemapA.transform.localPosition += Vector3.left * movement;
        tilemapB.transform.localPosition += Vector3.left * movement;

        tilemapHindernisseA.transform.localPosition += Vector3.left * movement;
        tilemapHindernisseB.transform.localPosition += Vector3.left * movement;

        tilemapStartzone.transform.localPosition += Vector3.left * movement;


        RecycleChunks();
        RecycleHindernisse();

        var aktiveBiome = biom_list
            .Where(b => b.Active)
            .Select(b => b.Biom)
            .ToList();

       foreach(Tilemap tilemap in aktiveBiome)
        {
            tilemap.transform.localPosition += Vector3.left * movement;
        }
    }


    private void RecycleChunks()
    {
        // A ist komplett links von B
        if (tilemapA.transform.position.x <= -chunkWidth)
        {
            tilemapA.transform.localPosition = Vector3.right * chunkWidth;
            GenerateChunk(tilemapA);
            nextBiom();
            deactivateBiom();
            return;
        }

        if (tilemapB.transform.position.x <= -chunkWidth)
        {
            tilemapB.transform.localPosition = Vector3.right * chunkWidth;
            GenerateChunk(tilemapB);
            nextBiom();
            deactivateBiom();
            return;
        }
    }

    private void RecycleHindernisse()
    {
        // A ist komplett links von B
        if (tilemapHindernisseA.transform.position.x <= -chunkWidth)
        {
            tilemapHindernisseA.transform.localPosition = Vector3.right * chunkWidth;
            GenerateHindernisse(tilemapHindernisseA);
            return;
        }

        if (tilemapHindernisseB.transform.position.x <= -chunkWidth)
        {
            tilemapHindernisseB.transform.localPosition = Vector3.right * chunkWidth;
            GenerateHindernisse(tilemapHindernisseB);
            return;
        }
    }


    private void GenerateChunk(Tilemap tilemap)
    {
        tilemap.ClearAllTiles();

        for (int x = xMin; x < xMin + tilemapWidth; x++)
        {
            for (int y = yMin; y < yMin + tilemapHeight; y++)
            {
                if (Random.Range(1, 10) > 8)
                {
                    tilemap.SetTile(
                        new Vector3Int(x, y, 0),
                        carpetTile
                    );
                }
            }
        }
    }

    private void GenerateHindernisse(Tilemap tilemap)
    {
        tilemap.ClearAllTiles();
        foreach (Transform child in tilemap.transform)
        {
            Destroy(child.gameObject);
        }

        int hindernisDistanz = 15;
        int hindernisMinY = yMin + 1;
        int hindernisMaxY = hindernisMinY + tilemapHeight - 5;

        for (int x = xMin; x < xMin + tilemapWidth; x += hindernisDistanz)
        {
            int hindernisIndex = Random.Range(0, HindernisPrefebs.Length - 1);
            int luecke = Random.Range(hindernisMinY, hindernisMaxY -2);
            for (int y = hindernisMinY; y < hindernisMaxY; y++)
            {
                if (y == luecke)
                {
                    y += 2;
                    continue;
                }

                GameObject hindernis = Instantiate(
                   HindernisPrefebs[hindernisIndex],
                   tilemap.transform
               );

                hindernis.transform.localPosition = new Vector3(x, y, transform.position.z);
            }
        }
    }

    private void nextBiom()
    {
        var inaktiveBiome = biom_list
            .Where(b => !b.Active)
            .ToList();

        int inaktiveBiomeCount = inaktiveBiome.Count();

        if (inaktiveBiomeCount == 0)
        { 
            return; 
        }
        int biomIndex = Random.Range(0, inaktiveBiomeCount);
        inaktiveBiome[biomIndex].Active = true;
        inaktiveBiome[biomIndex].Biom.transform.localPosition = Vector3.right * chunkWidth;
    }

    private void deactivateBiom()
    {
        var aktiveBiome = biom_list
            .Where(b => b.Active)
            .ToList();

        foreach (BiomActivMap biomActivMap in aktiveBiome)
        {
            if (biomActivMap.Biom.transform.position.x < -(chunkWidth))
            {
                biomActivMap.Active = false;
                tilemapStartzone.ClearAllTiles();
            }
        }
    }
}