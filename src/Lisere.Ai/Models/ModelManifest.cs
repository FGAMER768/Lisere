namespace Lisere.Ai.Models;

public sealed record ModelManifest(
    string Id,
    string DisplayName,
    string Family,
    string File,
    string Sha256,
    int Scale,
    string InputName,
    string OutputName,
    int TileSize,
    string Plane,
    string License,
    string Source,
    string Description,
    // Coût mesuré du modèle, en secondes par mégapixel d'entrée. Sert à annoncer
    // une durée honnête avant un rendu neuronal ; 0 laisse l'estimation générique.
    double SecondsPerMegapixel = 0.0,
    // Modèle trop lent pour une frame de vidéo : la page Vidéo ne le propose pas.
    bool PhotoOnly = false,
    // Multiple imposé à la taille d'entrée : HAT partitionne en fenêtres de 16
    // et son Reshape échoue sur 264 (tuile 256 plus le contexte). 1 = libre.
    int TileAlign = 1);

public sealed record CatalogModel(
    ModelManifest Manifest,
    string FullPath,
    bool IsVerified,
    string? Issue)
{
    /// <summary>
    /// Un modèle vérifié tourne ; un modèle local sans empreinte aussi, mais il
    /// est signalé à l'utilisateur. Une empreinte qui ne correspond pas bloque.
    /// </summary>
    public bool IsRunnable => IsVerified || string.IsNullOrWhiteSpace(Manifest.Sha256);
}
