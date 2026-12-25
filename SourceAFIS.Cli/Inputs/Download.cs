// Part of SourceAFIS CLI for .NET: https://sourceafis.machinezoo.com/cli
using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading;
using SourceAFIS.Cli.Config;
using SourceAFIS.Cli.Utils;

namespace SourceAFIS.Cli.Inputs
{
    static class Download
    {
        static string Url(Dataset dataset) => dataset.Code switch
        {
            DatasetCode.Fvc2000_1B => "https://sourceafis.machinezoo.com/datasets/fvc2000-1b.zip",
            DatasetCode.Fvc2000_2B => "https://sourceafis.machinezoo.com/datasets/fvc2000-2b.zip",
            DatasetCode.Fvc2000_3B => "https://sourceafis.machinezoo.com/datasets/fvc2000-3b.zip",
            DatasetCode.Fvc2000_4B => "https://sourceafis.machinezoo.com/datasets/fvc2000-4b.zip",
            DatasetCode.Fvc2002_1B => "https://sourceafis.machinezoo.com/datasets/fvc2002-1b.zip",
            DatasetCode.Fvc2002_2B => "https://sourceafis.machinezoo.com/datasets/fvc2002-2b.zip",
            DatasetCode.Fvc2002_3B => "https://sourceafis.machinezoo.com/datasets/fvc2002-3b.zip",
            DatasetCode.Fvc2002_4B => "https://sourceafis.machinezoo.com/datasets/fvc2002-4b.zip",
            DatasetCode.Fvc2004_1B => "https://sourceafis.machinezoo.com/datasets/fvc2004-1b.zip",
            DatasetCode.Fvc2004_2B => "https://sourceafis.machinezoo.com/datasets/fvc2004-2b.zip",
            DatasetCode.Fvc2004_3B => "https://sourceafis.machinezoo.com/datasets/fvc2004-3b.zip",
            DatasetCode.Fvc2004_4B => "https://sourceafis.machinezoo.com/datasets/fvc2004-4b.zip",
            _ => throw new ArgumentException(),
        };
        public static string Location(Dataset dataset) => Path.Combine(Configuration.Home, "inputs", "grayscale", dataset.Name);
        static int reported;
        static readonly HttpClient client = new HttpClient();
        public static string Unpack(Dataset dataset)
        {
            var directory = Location(dataset);
            if (!Directory.Exists(directory))
            {
                var url = Url(dataset);
                var temporary = Path.Combine(Path.GetDirectoryName(directory), "tmp");
                if (Directory.Exists(temporary))
                    Directory.Delete(temporary, true);
                Directory.CreateDirectory(temporary);
                if (Interlocked.Exchange(ref reported, 1) == 0)
                    Pretty.Print("Downloading sample fingerprints...");
                var download = temporary + ".zip";
                File.WriteAllBytes(download, client.GetByteArrayAsync(url).Result);
                ZipFile.ExtractToDirectory(download, temporary);
                File.Delete(download);
                Directory.Move(temporary, directory);
            }
            return directory;
        }
    }
}
