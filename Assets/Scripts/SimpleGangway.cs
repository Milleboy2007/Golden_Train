using UnityEngine;

// Soufflet simple entre deux wagons, fait avec des cubes.
// Le soufflet s'étend le long de l'axe Z (la flèche bleue) de l'objet.
public class SimpleGangway : MonoBehaviour
{
    [Header("Taille (mets la taille du bout de ton wagon)")]
    public float width = 2.2f;     // largeur
    public float height = 2.6f;    // hauteur
    public float length = 1.5f;    // distance entre les deux wagons

    [Header("Plis")]
    public int pleats = 8;         // nombre de plis
    public float pleatSize = 0.9f; // 1 = pas de plis, 0.8 = plis profonds

    [Header("Cadres aux extrémités (les attaches)")]
    public float frameThickness = 0.15f;
    public float frameExtra = 0.15f; // le cadre dépasse un peu du soufflet

    [Header("Matériaux (facultatif)")]
    public Material rubberMaterial;
    public Material frameMaterial;

    // Clic droit sur le nom du script dans l'Inspector -> "Générer le soufflet"
    [ContextMenu("Générer le soufflet")]
    void Generate()
    {
        // 1. On efface l'ancien soufflet (si on regénère)
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        // 2. Si tu n'as pas mis de matériau, on en fabrique deux simples
        Material rubber = rubberMaterial != null ? rubberMaterial : MakeMaterial(new Color(0.12f, 0.12f, 0.13f));
        Material frame = frameMaterial != null ? frameMaterial : MakeMaterial(new Color(0.45f, 0.45f, 0.48f));

        // 3. Les plis : des "tranches" alignées le long de Z
        int count = pleats * 2;               // grand + petit = 1 pli
        float sliceLength = length / count;   // épaisseur d'une tranche

        for (int i = 0; i < count; i++)
        {
            float z = -length / 2f + sliceLength * (i + 0.5f);
            float s = (i % 2 == 0) ? 1f : pleatSize;   // une tranche sur deux est plus petite

            MakeBox("Pli " + i,
                    new Vector3(0, 0, z),
                    new Vector3(width * s, height * s, sliceLength),
                    rubber);
        }

        // 4. Les deux cadres, un à chaque bout
        float frameZ = length / 2f + frameThickness / 2f;
        Vector3 frameSize = new Vector3(width + frameExtra, height + frameExtra, frameThickness);

        MakeBox("Cadre A", new Vector3(0, 0, -frameZ), frameSize, frame);
        MakeBox("Cadre B", new Vector3(0, 0, frameZ), frameSize, frame);
    }

    // Crée un cube, le range sous cet objet, lui donne une position, une taille et un matériau
    void MakeBox(string boxName, Vector3 position, Vector3 size, Material mat)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = boxName;
        box.transform.SetParent(transform, false);
        box.transform.localPosition = position;
        box.transform.localScale = size;
        box.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }

    // Fabrique un matériau de couleur unie (marche avec URP ou Standard)
    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material m = new Material(shader);
        m.color = color;
        return m;
    }
}