using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Kopiuje plik THIRD-PARTY-NOTICES.txt z katalogu głównego projektu do folderu docelowego buildu.
/// </summary>
public class CopyNoticesOnBuild : IPostprocessBuildWithReport
{
    private const string NoticesFileName = "THIRD-PARTY-NOTICES.txt";

    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        string projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
        if (string.IsNullOrEmpty(projectRoot))
        {
            return;
        }

        string sourcePath = Path.Combine(projectRoot, NoticesFileName);
        if (!File.Exists(sourcePath))
        {
            Debug.LogWarning($"[CopyNoticesOnBuild] Nie znaleziono pliku: {sourcePath}");
            return;
        }

        string buildDir = Path.GetDirectoryName(report.summary.outputPath);
        if (string.IsNullOrEmpty(buildDir))
        {
            Debug.LogWarning($"[CopyNoticesOnBuild] Nie udało się ustalić katalogu buildu dla: {report.summary.outputPath}");
            return;
        }

        string destPath = Path.Combine(buildDir, NoticesFileName);
        File.Copy(sourcePath, destPath, overwrite: true);
        Debug.Log($"[CopyNoticesOnBuild] Skopiowano {NoticesFileName} do: {destPath}");
    }
}
