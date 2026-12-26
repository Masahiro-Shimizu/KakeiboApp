using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace KakeiboApp
{
    // 保存場所を決める係。家計簿と固定費の両方から使う
    internal static class DataFolder
{
    private const string FolderName = "家計簿";

    // ファイル名を受け取って、「ドキュメント\家計簿\ファイル名」を返す
    public static string GetFilePath(string fileName)
    {
        // ドキュメントの場所を調べる(PCごとに違う)
        string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        // 「ドキュメント」と「家計簿」をつなげて、フォルダの場所を作る
        string folderPath = Path.Combine(documentsPath, FolderName);

        // フォルダを作る(もうあるときは何もしない)
        Directory.CreateDirectory(folderPath);

        // フォルダの場所とファイル名をつなげて返す
        return Path.Combine(folderPath, fileName);
    }
}
}