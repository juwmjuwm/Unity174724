using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Kopiuje plik CREDITS.md z katalogu głównego projektu do folderu docelowego buildu.
/// </summary>
public class CopyCreditsOnBuild : IPostprocessBuildWithReport
{
    private const string CreditsFileName = "CREDITS.md";

    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        string projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
        if (string.IsNullOrEmpty(projectRoot))
        {
            return;
        }

        string sourcePath = Path.Combine(projectRoot, CreditsFileName);
        if (!File.Exists(sourcePath))
        {
            Debug.LogWarning($"[CopyCreditsOnBuild] Nie znaleziono pliku: {sourcePath}");
            return;
        }

        string buildDir = Path.GetDirectoryName(report.summary.outputPath);
        if (string.IsNullOrEmpty(buildDir))
        {
            Debug.LogWarning($"[CopyCreditsOnBuild] Nie udało się ustalić katalogu buildu dla: {report.summary.outputPath}");
            return;
        }

        string destPath = Path.Combine(buildDir, CreditsFileName);
        File.Copy(sourcePath, destPath, overwrite: true);
        Debug.Log($"[CopyCreditsOnBuild] Skopiowano {CreditsFileName} do: {destPath}");
    }
}
