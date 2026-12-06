using System;



// Structure représentant un point ou un vecteur 3D
[Serializable]
public struct Vec3
{
    public float x;
    public float y;
    public float z;

    public Vec3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    // Opérateurs mathématiques utiles
    public static Vec3 operator +(Vec3 a, Vec3 b) => new Vec3(a.x + b.x, a.y + b.y, a.z + b.z);
    public static Vec3 operator -(Vec3 a, Vec3 b) => new Vec3(a.x - b.x, a.y - b.y, a.z - b.z);
    public static Vec3 operator *(Vec3 a, float s) => new Vec3(a.x * s, a.y * s, a.z * s);
    public static Vec3 operator /(Vec3 a, float s) => new Vec3(a.x / s, a.y / s, a.z / s);

    // Produit vectoriel (exo4)
    public static Vec3 Cross(Vec3 a, Vec3 b)
    {
        return new Vec3(
            a.y * b.z - a.z * b.y,
            a.z * b.x - a.x * b.z,
            a.x * b.y - a.y * b.x
        );
    }

    // Norme (longueur) du vecteur
    public float Magnitude()
    {
        return (float)Math.Sqrt(x * x + y * y + z * z);
    }

    // Normalisation manuelle
    public Vec3 Normalized()
    {
        float mag = Magnitude();
        if (mag > 1e-8f)
            return this / mag;
        return new Vec3(0, 0, 0);
    }
}

// Structure représentant une facette triangulaire (3 indices de sommets)
[Serializable]
public struct Triangle
{
    public int v0;
    public int v1;
    public int v2;

    public Triangle(int v0, int v1, int v2)
    {
        this.v0 = v0;
        this.v1 = v1;
        this.v2 = v2;
    }
}

// Structure globale du maillage indexé
[Serializable]
public class CustomMesh
{
    public Vec3[] vertices;       // Tableau des sommets
    public Triangle[] triangles;  // Tableau des facettes triangulaires
    public Vec3[] faceNormals;    // Tableau des normales par facette (pour l'Ex 4)

    public CustomMesh(int vertexCount, int triangleCount)
    {
        vertices = new Vec3[vertexCount];
        triangles = new Triangle[triangleCount];
        faceNormals = new Vec3[triangleCount];
    }
}