#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// IMPORTANTE: este arquivo precisa ficar dentro de uma pasta chamada "Editor"
/// em algum lugar do seu projeto Unity (ex: Assets/Scripts/Editor/), senão o
/// build vai falhar. Ele já foi entregue dentro de uma pasta "Editor/".
///
/// Adiciona um botão ao Inspector do PixelSpriteParticleSetup que configura
/// automaticamente o ParticleSystem para pixel art: corrige o import da
/// textura (filtro Point, sem compressão), liga o módulo Texture Sheet
/// Animation com a grade informada, e ajusta o Renderer para Billboard.
/// </summary>
[CustomEditor(typeof(PixelSpriteParticleSetup))]
public class PixelSpriteParticleSetupEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PixelSpriteParticleSetup config = (PixelSpriteParticleSetup)target;

        EditorGUILayout.Space();
        if (GUILayout.Button("Aplicar Configuração Pixel Art", GUILayout.Height(30)))
        {
            Aplicar(config);
        }

        EditorGUILayout.HelpBox(
            "Isso ajusta o import da spritesheet (filtro Point, sem compressão, sem mipmaps), " +
            "configura o Texture Sheet Animation com a grade Colunas x Linhas, e troca o " +
            "Renderer para Billboard com um material gerado automaticamente.",
            MessageType.Info);
    }

    private void Aplicar(PixelSpriteParticleSetup config)
    {
        if (config.spriteSheet == null)
        {
            EditorUtility.DisplayDialog("Faltando spritesheet",
                "Arraste uma textura no campo 'Sprite Sheet' antes de aplicar.", "OK");
            return;
        }

        // 1. Corrige o import da textura para pixel art
        string caminho = AssetDatabase.GetAssetPath(config.spriteSheet);
        TextureImporter importer = AssetImporter.GetAtPath(caminho) as TextureImporter;
        if (importer != null)
        {
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            AssetDatabase.ImportAsset(caminho, ImportAssetOptions.ForceUpdate);
        }

        ParticleSystem ps = config.GetComponent<ParticleSystem>();
        if (ps == null) return;

        // 2. Módulo Texture Sheet Animation (a "flipbook" da spritesheet)
        ParticleSystem.TextureSheetAnimationModule sheet = ps.textureSheetAnimation;
        sheet.enabled = true;
        sheet.mode = ParticleSystemAnimationMode.Grid;
        sheet.numTilesX = config.colunas;
        sheet.numTilesY = config.linhas;
        sheet.animation = ParticleSystemAnimationType.WholeSheet;
        sheet.frameOverTime = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 0, 1, 1));
        sheet.cycleCount = Mathf.Max(1, Mathf.RoundToInt(config.ciclos));

        int totalQuadros = config.colunas * config.linhas;
        sheet.startFrame = config.quadroInicialAleatorio
            ? new ParticleSystem.MinMaxCurve(0f, totalQuadros)
            : new ParticleSystem.MinMaxCurve(0f);

        // 3. Tamanho e espaço de simulação (mundo, para não esticar/girar com a câmera do jeito errado)
        ParticleSystem.MainModule main = ps.main;
        main.startSize = config.tamanhoParticula;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // 4. Renderer em Billboard, sempre de frente pra câmera — evita distorcer o pixel art
        ParticleSystemRenderer renderer = config.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.alignment = ParticleSystemRenderSpace.View;
            renderer.minParticleSize = 0f;

            Shader shader = config.shaderParticula != null ? config.shaderParticula : Shader.Find("Sprites/Default");
            Material material = new Material(shader);
            material.mainTexture = config.spriteSheet;

            string pastaMateriais = "Assets/Materials/ParticulasPixelArt";
            if (!AssetDatabase.IsValidFolder(pastaMateriais))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Materials"))
                    AssetDatabase.CreateFolder("Assets", "Materials");
                AssetDatabase.CreateFolder("Assets/Materials", "ParticulasPixelArt");
            }

            string caminhoMaterial = AssetDatabase.GenerateUniqueAssetPath(
                $"{pastaMateriais}/M_{config.gameObject.name}.mat");
            AssetDatabase.CreateAsset(material, caminhoMaterial);
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(caminhoMaterial);
        }

        EditorUtility.SetDirty(ps);
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();

        Debug.Log($"[PixelSpriteParticleSetup] Configuração pixel art aplicada em '{config.gameObject.name}'.");
    }
}
#endif