using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Makes simple flat-sided shapes and saves them in Assets/Meshes.
// Open it from the menu: Ship Ship > Create Low Poly Shape.
//
// Top radius 0 makes a cone. The same top and bottom radius makes a column.
// 3 sides makes a prism, which is a roof when it lies on its side.
public class LowPolyShapeWizard : ScriptableWizard
{
    const string Folder = "Assets/Meshes";

    public string shapeName = "NewShape";
    [Range(3, 32)] public int sides = 6;
    [Min(0)] public float bottomRadius = 1;
    [Min(0)] public float topRadius = 0;
    [Min(0.01f)] public float height = 1;

    [MenuItem("Ship Ship/Create Low Poly Shape")]
    static void Open()
    {
        DisplayWizard<LowPolyShapeWizard>("Create Low Poly Shape", "Create");
    }

    void OnWizardCreate()
    {
        Selection.activeObject = SaveShape(shapeName, sides, bottomRadius, topRadius, height);
    }

    public static Mesh SaveShape(string name, int sides, float bottomRadius, float topRadius, float height)
    {
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets", "Meshes");

        Mesh mesh = BuildShape(sides, bottomRadius, topRadius, height);
        string path = AssetDatabase.GenerateUniqueAssetPath($"{Folder}/{name}.asset");
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    // The shape stands on y = 0, so it is easy to place on the ground.
    static Mesh BuildShape(int sides, float bottomRadius, float topRadius, float height)
    {
        var vertices = new List<Vector3>();
        Vector3 topCenter = Vector3.up * height;

        for (int i = 0; i < sides; i++)
        {
            Vector3 direction = CornerDirection(i, sides);
            Vector3 nextDirection = CornerDirection(i + 1, sides);

            Vector3 bottom = direction * bottomRadius;
            Vector3 nextBottom = nextDirection * bottomRadius;
            Vector3 top = topCenter + direction * topRadius;
            Vector3 nextTop = topCenter + nextDirection * topRadius;

            if (bottomRadius > 0)
            {
                AddTriangle(vertices, bottom, nextBottom, nextTop);
                AddTriangle(vertices, Vector3.zero, nextBottom, bottom);
            }

            if (topRadius > 0)
            {
                AddTriangle(vertices, bottom, nextTop, top);
                AddTriangle(vertices, topCenter, top, nextTop);
            }
        }

        // Triangles don't share corners. That is what gives each face a sharp, flat look.
        var triangles = new int[vertices.Count];
        for (int i = 0; i < triangles.Length; i++)
            triangles[i] = i;

        var mesh = new Mesh();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    // The half step makes a 4-sided shape line up with Unity's cube.
    static Vector3 CornerDirection(int index, int sides)
    {
        float angle = (index + 0.5f) * 2 * Mathf.PI / sides;
        return new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle));
    }

    static void AddTriangle(List<Vector3> vertices, Vector3 a, Vector3 b, Vector3 c)
    {
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
    }
}
