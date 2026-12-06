# M2_modelisation_geometrique_TP2

Ce dépôt contient les scripts C# réalisés dans le cadre du TP sur les maillages 3D sous Unity. L'objectif est de charger, manipuler, éclairer et exporter des modèles 3D au format ASCII .off en utilisant des structures de données personnalisées (sans passer par les fonctions géométriques natives d'Unity).


Contenu du dépôt :
  - MeshStructures.cs : Définit nos propres structures de données (Vec3, Triangle, CustomMesh) ainsi que les opérations vectorielles de base (norme, normalisation, produit vectoriel)
  - OffMeshController.cs : Script Unity principal qui gère tout le pipeline :
    . Chargement d'un fichier .off en mémoire (LoadOFF).
    . Centrage du maillage autour de l'origine (0, 0, 0) via son centre de gravité (CenterMesh).
    . Normalisation de la taille dans le cube [-1, 1]^3 (NormalizeMesh).
    . Calcul manuel des normales par triangle pour l'éclairage (ComputeFaceNormals).
    . Suppression de n faces et des sommets associés (RemoveFacesAndVertices), suivie de l'exportation vers un nouveau fichier .off (SaveOFF).
  
  - bunny.off : Modèle 3D d'origine utilisé pour les tests.
  - bunny_edited.off : Exemple de modèle généré après suppression de faces et exportation (visualisable dans MeshLab).
