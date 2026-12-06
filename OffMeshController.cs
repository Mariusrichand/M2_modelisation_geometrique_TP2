using System;
using System.IO;
using System.Globalization;
using UnityEngine;
using System.Collections.Generic;


[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class OffMeshController : MonoBehaviour
{
    [Header("Paramètres du fichier")]
    public string filePath = "Models/bunny.off";

    // Notre structure de données personnelle
    private CustomMesh myMesh;

    public int facesToRemove = 500;
    public string exportFileName = "Models/bunny_edited.off";


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string fullPath = Path.Combine(Application.dataPath, filePath);
        myMesh = LoadOFF(fullPath);

        if (myMesh != null)
        {
            // Exercice 2
            // Centrage autour de (0, 0, 0)
            CenterMesh(myMesh);

            // Exercice 3
            // Mise à l'échelle dans [-1, 1]
            NormalizeMesh(myMesh);

            // Exercice 5 : Suppression de n faces + sommets liés
            RemoveFacesAndVertices(myMesh, facesToRemove);

            // Exercice 4
            ComputeFaceNormals(myMesh);

            // Mise à jour de l'affichage
            RenderCustomMesh(myMesh);

            // Exercice 5
            // Export vers un nouveau fichier .off
            string exportPath = Path.Combine(Application.dataPath, exportFileName);
            SaveOFF(myMesh, exportPath);
        }
    }


    // Lit un fichier .off et remplit notre structure CustomMesh.
    public CustomMesh LoadOFF(string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogError($"Fichier introuvable : {path}");
            return null;
        }

        // Lecture de toutes les lignes du fichier
        string[] rawLines = File.ReadAllLines(path);

        // nettoyage : on ignore les lignes vides et les éventuels commentaires (#)
        System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string>();
        foreach (string line in rawLines)
        {
            string trimmed = line.Trim();
            if (!string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith("#"))
            {
                lines.Add(trimmed);
            }
        }

        int cursor = 0;

        // Vérification de l'en-tête "OFF"
        if (lines[cursor++] != "OFF")
        {
            Debug.LogError("En-tête invalide : le fichier doit commencer par OFF.");
            return null;
        }

        // Lecture des dimensions : nb_sommets nb_facettes nb_arêtes
        string[] headerCounts = lines[cursor++].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        int nbVertices = int.Parse(headerCounts[0]);
        int nbFaces = int.Parse(headerCounts[1]);

        // Allocation de notre structure sur mesure
        CustomMesh loadedMesh = new CustomMesh(nbVertices, nbFaces);

        // Chargement des sommets dans loadedMesh.vertices
        for (int i = 0; i < nbVertices; i++)
        {
            string[] tokens = lines[cursor++].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            float x = float.Parse(tokens[0], CultureInfo.InvariantCulture);
            float y = float.Parse(tokens[1], CultureInfo.InvariantCulture);
            float z = float.Parse(tokens[2], CultureInfo.InvariantCulture);

            loadedMesh.vertices[i] = new Vec3(x, y, z);
        }

        // Chargement des facettes dans loadedMesh.triangles
        for (int i = 0; i < nbFaces; i++)
        {
            string[] tokens = lines[cursor++].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int vertexPerFace = int.Parse(tokens[0]);

            if (vertexPerFace != 3)
            {
                Debug.LogWarning($"Facette {i} ignorée ou tronquée : {vertexPerFace} sommets au lieu de 3.");
            }

            int v0 = int.Parse(tokens[1]);
            int v1 = int.Parse(tokens[2]);
            int v2 = int.Parse(tokens[3]);

            loadedMesh.triangles[i] = new Triangle(v0, v1, v2);
        }

        Debug.Log($"Chargement terminé : {nbVertices} sommets et {nbFaces} facettes stockés dans CustomMesh.");
        return loadedMesh;
    }

    // Pont minimaliste entre notre CustomMesh et le composant de rendu Unity.
    private void RenderCustomMesh(CustomMesh source)
    {
        UnityEngine.Mesh unityMesh = new UnityEngine.Mesh();
        unityMesh.name = "CustomOFFRender";


        int triCount = source.triangles.Length;

        // Pour afficher des normales par triangle (Flat Shading) dans Unity,
        // chaque triangle reçoit ses 3 propres sommets et sa normale de facette.
        Vector3[] gpuVertices = new Vector3[triCount * 3];
        Vector3[] gpuNormals = new Vector3[triCount * 3];
        int[] gpuTriangles = new int[triCount * 3];

        for (int i = 0; i < triCount; i++)
        {
            Triangle tri = source.triangles[i];
            Vec3 n = source.faceNormals[i];
            Vector3 unityNormal = new Vector3(n.x, n.y, n.z);

            Vec3 p0 = source.vertices[tri.v0];
            Vec3 p1 = source.vertices[tri.v1];
            Vec3 p2 = source.vertices[tri.v2];

            int baseIdx = i * 3;

            gpuVertices[baseIdx + 0] = new Vector3(p0.x, p0.y, p0.z);
            gpuVertices[baseIdx + 1] = new Vector3(p1.x, p1.y, p1.z);
            gpuVertices[baseIdx + 2] = new Vector3(p2.x, p2.y, p2.z);

            // Les 3 sommets du triangle reçoivent la normale de la facette
            gpuNormals[baseIdx + 0] = unityNormal;
            gpuNormals[baseIdx + 1] = unityNormal;
            gpuNormals[baseIdx + 2] = unityNormal;

            gpuTriangles[baseIdx + 0] = baseIdx + 0;
            gpuTriangles[baseIdx + 1] = baseIdx + 1;
            gpuTriangles[baseIdx + 2] = baseIdx + 2;
        }

        unityMesh.vertices = gpuVertices;
        unityMesh.triangles = gpuTriangles;
        unityMesh.normals = gpuNormals; // On utilise nos normales (plus de RecalculateNormals)

        GetComponent<MeshFilter>().mesh = unityMesh;
    }

    
    // Calcule l'isobarycentre (centre de gravité) des sommets du maillage.
    public Vec3 ComputeCentroid(CustomMesh mesh)
    {
        if (mesh == null || mesh.vertices == null || mesh.vertices.Length == 0)
            return new Vec3(0, 0, 0);

        Vec3 sum = new Vec3(0, 0, 0);
        int count = mesh.vertices.Length;

        for (int i = 0; i < count; i++)
        {
            sum += mesh.vertices[i];
        }

        return sum / count;
    }


    // Centre le maillage autour de l'origine (0, 0, 0) en soustrayant le centre de gravité à chaque sommet.
    public void CenterMesh(CustomMesh mesh)
    {
        Vec3 centroid = ComputeCentroid(mesh);

        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            mesh.vertices[i] -= centroid;
        }

        Debug.Log($"Maillage centré. Ancien centre de gravité : ({centroid.x}, {centroid.y}, {centroid.z})");
    }


    // Normalise la taille du maillage pour que toutes ses coordonnées soient comprises dans [-1, 1].
    public void NormalizeMesh(CustomMesh mesh)
    {
        if (mesh == null || mesh.vertices == null || mesh.vertices.Length == 0)
            return;

        float maxAbsCoord = 0f;

        // Recherche de la plus grande coordonnée en valeur absolue
        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            float absX = Math.Abs(mesh.vertices[i].x);
            float absY = Math.Abs(mesh.vertices[i].y);
            float absZ = Math.Abs(mesh.vertices[i].z);

            if (absX > maxAbsCoord) maxAbsCoord = absX;
            if (absY > maxAbsCoord) maxAbsCoord = absY;
            if (absZ > maxAbsCoord) maxAbsCoord = absZ;
        }

        // Division uniforme de tous les sommets (sécurité contre la division par zéro)
        if (maxAbsCoord > 1e-8f)
        {
            for (int i = 0; i < mesh.vertices.Length; i++)
            {
                mesh.vertices[i] /= maxAbsCoord;
            }
        }

        Debug.Log($"Maillage normalisé (facteur max initial : {maxAbsCoord}).");
    }


    // Calcule et normalise la normale de chaque triangle du maillage.
    public void ComputeFaceNormals(CustomMesh mesh)
    {
        if (mesh == null || mesh.triangles == null)
            return;

        int triCount = mesh.triangles.Length;
        mesh.faceNormals = new Vec3[triCount];

        for (int i = 0; i < triCount; i++)
        {
            Triangle tri = mesh.triangles[i];

            Vec3 p0 = mesh.vertices[tri.v0];
            Vec3 p1 = mesh.vertices[tri.v1];
            Vec3 p2 = mesh.vertices[tri.v2];

            // Deux arêtes du triangle
            Vec3 u = p1 - p0;
            Vec3 v = p2 - p0;

            // Produit vectoriel + normalisation manuelle (définis dans MeshStructures.cs)
            // Si l'éclairage est inversé, utilise Vec3.Cross(v, u)
            Vec3 normal = Vec3.Cross(u, v).Normalized();

            mesh.faceNormals[i] = normal;
        }

        Debug.Log($"Normales calculées pour {triCount} triangles.");
    }



    // Exercice 5 

    public void RemoveFacesAndVertices(CustomMesh mesh, int n)
    {
        if (mesh == null || mesh.triangles == null || mesh.vertices == null)
            return;

        int oldVertexCount = mesh.vertices.Length;
        int oldTriCount = mesh.triangles.Length;

        if (n <= 0 || n >= oldTriCount)
        {
            Debug.LogWarning("Nombre de faces à supprimer invalide.");
            return;
        }

        // Marquer les sommets liés aux n dernières faces (ou n premières)
        bool[] isVertexDeleted = new bool[oldVertexCount];
        int startRemoveIndex = oldTriCount - n; // On supprime les n dernières faces

        for (int i = startRemoveIndex; i < oldTriCount; i++)
        {
            Triangle tri = mesh.triangles[i];
            isVertexDeleted[tri.v0] = true;
            isVertexDeleted[tri.v1] = true;
            isVertexDeleted[tri.v2] = true;
        }

        // Créer la nouvelle liste de sommets et la table de réindexation (ancien indice -> nouvel indice)
        List<Vec3> newVertices = new List<Vec3>();
        int[] indexRemap = new int[oldVertexCount];

        for (int i = 0; i < oldVertexCount; i++)
        {
            if (!isVertexDeleted[i])
            {
                indexRemap[i] = newVertices.Count;
                newVertices.Add(mesh.vertices[i]);
            }
            else
            {
                indexRemap[i] = -1; // Marqué comme supprimé
            }
        }

        // Conserver uniquement les triangles dont les 3 sommets existent encore, avec leurs nouveaux indices
        List<Triangle> newTriangles = new List<Triangle>();
        for (int i = 0; i < startRemoveIndex; i++)
        {
            Triangle tri = mesh.triangles[i];

            if (!isVertexDeleted[tri.v0] && !isVertexDeleted[tri.v1] && !isVertexDeleted[tri.v2])
            {
                newTriangles.Add(new Triangle(
                    indexRemap[tri.v0],
                    indexRemap[tri.v1],
                    indexRemap[tri.v2]
                ));
            }
        }

        // Mise à jour de notre CustomMesh
        mesh.vertices = newVertices.ToArray();
        mesh.triangles = newTriangles.ToArray();

        Debug.Log($"Suppression effectuée : {mesh.vertices.Length} sommets restants (sur {oldVertexCount}), {mesh.triangles.Length} triangles restants (sur {oldTriCount}).");
    }

    // Exporte le CustomMesh dans un fichier au format ASCII .off.
    public void SaveOFF(CustomMesh mesh, string outputPath)
    {
        if (mesh == null)
            return;

        using (StreamWriter writer = new StreamWriter(outputPath))
        {
            // En-tête obligatoire
            writer.WriteLine("OFF");

            // Nombre de sommets, nombre de facettes, nombre d'arêtes (0)
            writer.WriteLine($"{mesh.vertices.Length} {mesh.triangles.Length} 0");

            // Écriture des coordonnées de chaque sommet (InvariantCulture pour garder le point '.')
            for (int i = 0; i < mesh.vertices.Length; i++)
            {
                Vec3 v = mesh.vertices[i];
                writer.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0} {1} {2}",
                    v.x, v.y, v.z
                ));
            }

            // Écriture des facettes triangulaires : "3 v0 v1 v2"
            for (int i = 0; i < mesh.triangles.Length; i++)
            {
                Triangle t = mesh.triangles[i];
                writer.WriteLine($"3 {t.v0} {t.v1} {t.v2}");
            }
        }

        Debug.Log($"Maillage exporté avec succès vers : {outputPath}");
    }

}
