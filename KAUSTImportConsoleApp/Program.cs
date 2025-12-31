// See https://aka.ms/new-console-template for more information
using KAUSTImportConsoleApp;

Console.WriteLine("Import files started.");

try
{
    string csvFilePath = "E:\\Work\\Projects\\KAUSTImportConsoleApp\\KAUSTImportConsoleApp\\sample_documents.csv";
    await DocumentDownloader.DownloadDocumentsFromCsv(csvFilePath);
    Console.WriteLine("Download completed successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}