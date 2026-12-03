// Outil temporaire de préparation à la migration Unity 6 (étape 0).
// À supprimer une fois la préparation terminée.
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class MigrationTools
{
    // Passe le projet en sérialisation texte et réécrit tous les assets.
    [MenuItem("Tools/Migration/Force Text + reserialize")]
    public static void ForceText()
    {
        EditorSettings.serializationMode = SerializationMode.ForceText;
        AssetDatabase.ForceReserializeAssets();
        AssetDatabase.SaveAssets();
        Debug.Log("[Migration] ForceText done");
    }

    // Liste chaque matériau du projet avec son shader, puis les shaders du dossier Assets/Shaders et leurs utilisateurs.
    [MenuItem("Tools/Migration/Shader usage report")]
    public static void ShaderReport()
    {
        var sb = new StringBuilder();
        var mats = AssetDatabase.FindAssets("t:Material", new[] { "Assets" })
            .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p).ToList();
        sb.AppendLine("# Materials (" + mats.Count + ")");
        foreach (var p in mats)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            var s = m != null && m.shader != null ? m.shader.name : "<null>";
            var sp = m != null && m.shader != null ? AssetDatabase.GetAssetPath(m.shader) : "";
            sb.AppendLine(p + "\t" + s + "\t" + sp);
        }
        sb.AppendLine();
        sb.AppendLine("# Shaders in Assets/Shaders and their dependents");
        var shaders = AssetDatabase.FindAssets("", new[] { "Assets/Shaders" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.EndsWith(".shader") || p.EndsWith(".shadergraph") || p.EndsWith(".shadersubgraph") || p.EndsWith(".hlsl"))
            .Distinct().OrderBy(p => p).ToList();
        var all = AssetDatabase.GetAllAssetPaths()
            .Where(p => p.StartsWith("Assets/") && (p.EndsWith(".mat") || p.EndsWith(".prefab") || p.EndsWith(".unity") || p.EndsWith(".shadergraph") || p.EndsWith(".shadersubgraph")))
            .ToList();
        foreach (var s in shaders)
        {
            var users = all.Where(a => a != s && AssetDatabase.GetDependencies(a, false).Contains(s)).ToList();
            sb.AppendLine(s + "\tusers=" + users.Count);
            foreach (var u in users) sb.AppendLine("    " + u);
        }
        File.WriteAllText("migration_shader_report.txt", sb.ToString());
        Debug.Log("[Migration] Shader report written");
    }

    // Point d'entrée en ligne de commande (-executeMethod MigrationTools.RunAll).
    public static void RunAll()
    {
        ForceText();
        ShaderReport();
    }
}
