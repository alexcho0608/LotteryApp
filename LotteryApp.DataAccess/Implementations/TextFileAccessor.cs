using LotteryApp.DataAccess.Interfaces;
using LotteryApp.Models;
using System.IO;
using System.IO.Pipelines;
using System.Text;

namespace LotteryApp.DataAccess.Implementations
{
    public class TextFileAccessor : IDataAccessor<LotteryGameConfiguration>
    {
        private string configFilename;

        public TextFileAccessor(string configFilename)
        {
            this.configFilename = configFilename;
        }

        public LotteryGameConfiguration GetConfigData()
        {
            StringBuilder stringBuilder = new StringBuilder();
            using (FileStream fs = new FileStream(configFilename, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    stringBuilder.AppendLine(line);
                }
            }
            var configuration = System.Text.Json.JsonSerializer.Deserialize<LotteryGameConfiguration>(stringBuilder.ToString()) ?? new LotteryGameConfiguration();

            return configuration;
        }
    }
}
