namespace KAUSTImportConsoleApp
{
    class DocumentDownloader
    {
        public static async Task DownloadDocumentsFromCsv(string csvFilePath)
        {
            if (!File.Exists(csvFilePath))
            {
                throw new FileNotFoundException($"CSV file not found: {csvFilePath}");
            }

            string outputDirectory = Path.Combine(Path.GetDirectoryName(csvFilePath), "Downloads");
            if (!Directory.Exists(outputDirectory))
                Directory.CreateDirectory(outputDirectory);

            string downloadedCsvPath = Path.Combine(Path.GetDirectoryName(csvFilePath), "downloaded_files.csv");
            bool csvFileExists = File.Exists(downloadedCsvPath);

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromMinutes(10);

                var lines = File.ReadAllLines(csvFilePath);

                bool hasHeaderRow = true;
                int startIndex = hasHeaderRow ? 1 : 0;
                // Skip header row
                for (int i = startIndex; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split(',');

                    if (parts.Length < 2)
                    {
                        Console.WriteLine($"Line {i + 1}: Invalid format, skipping.");
                        continue;
                    }

                    string email = parts[0].Trim();
                    string url = parts[1].Trim();

                    try
                    {
                        Console.WriteLine($"- Downloading {url} ...");
                        await DownloadFile(httpClient, url, email, outputDirectory);
                        Console.WriteLine($"- Downloaded {url} for {email}");
                        AppendToDownloadedCsv(downloadedCsvPath, email, url, !csvFileExists);
                        csvFileExists = true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"- Error downloading for {email}: {ex.Message}");
                    }
                }
            }
        }

        private static async Task DownloadFile(HttpClient httpClient, string url, string email, string outputDirectory)
        {
            // Download the file
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            // Get file extension from URL
            string extension = GetFileExtension(url);

            // Create filename: email + extension
            string filename = Path.Combine(outputDirectory, email + extension);

            // Save the file
            using (var contentStream = await response.Content.ReadAsStreamAsync())
            {
                using (var fileStream = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await contentStream.CopyToAsync(fileStream);
                }
            }
        }

        private static string GetFileExtension(string url)
        {
            // Remove query parameters
            string path = url.Split('?')[0];

            // Extract extension
            string extension = Path.GetExtension(path);

            return string.IsNullOrEmpty(extension) ? "" : extension;
        }

        private static void AppendToDownloadedCsv(string csvPath, string email, string url, bool writeHeader)
        {
            using (var writer = new StreamWriter(csvPath, append: true))
            {
                if (writeHeader)
                {
                    writer.WriteLine("email,url");
                }
                writer.WriteLine($"{email},{url}");
            }
        }
    }
}
