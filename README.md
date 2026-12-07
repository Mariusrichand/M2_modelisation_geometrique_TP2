# Lien du dépot : https://github.com/Mariusrichand/M2_modelisation_geometrique_TP2

# M2_modelisation_geometrique_TP2

Ce dépôt contient les scripts C# réalisés dans le cadre du TP sur les maillages 3D sous Unity. L'objectif est de charger, manipuler, éclairer et exporter des modèles 3D au format ASCII .off en utilisant des structures de données personnalisées (sans passer par les fonctions géométriques natives d'Unity).


## Contenu du dépôt :
  - MeshStructures.cs : Définit nos propres structures de données (Vec3, Triangle, CustomMesh) ainsi que les opérations vectorielles de base (norme, normalisation, produit vectoriel)
  - OffMeshController.cs : Script Unity principal qui gère tout le pipeline :
    - Chargement d'un fichier .off en mémoire (LoadOFF).
    - Centrage du maillage autour de l'origine (0, 0, 0) via son centre de gravité (CenterMesh).
    - Normalisation de la taille dans le cube (NormalizeMesh).
    - Calcul manuel des normales par triangle pour l'éclairage (ComputeFaceNormals).
    - Suppression de n faces et des sommets associés (RemoveFacesAndVertices), suivie de l'exportation vers un nouveau fichier .off (SaveOFF).
  
  - bunny.off : Modèle 3D d'origine utilisé pour les tests.
  - bunny_edited.off : Exemple de modèle généré après suppression de faces et exportation (visualisable dans MeshLab).


## Comment l'utiliser dans Unity

1. Créer un projet Unity (3D).
2. Importer les fichiers :
  Placer MeshStructures.cs et OffMeshController.cs dans le dossier Assets/ (ou Assets/Scripts/).
  Placer bunny.off dans Assets/ (ou Assets/Models/).

3. Configurer la scène :
  Créer un objet vide (Create Empty) dans la hiérarchie et le placer en (0, 0, 0).
  Glisser le script OffMeshController.cs sur cet objet vide.
  Assigner un matériau basique dans le MeshRenderer pour voir l'éclairage.

4. Configurer et lancer :
  Dans l'Inspector du script OffMeshController, vérifier le chemin File Path (ex: bunny.off s'il est directement dans Assets/), le nombre de faces à supprimer (Faces To Remove) et le nom du fichier de sortie (Export File Name).
  Cliquer sur Play : le modèle s'affiche centré, normalisé et éclairé, et le fichier exporté est créé dans Assets/.
