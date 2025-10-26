using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using ClosedXML.Excel;

namespace DailyTimeWrite
{
    public class WriteTimeToExcelFunction
    {
        private readonly ILogger _logger;

        public WriteTimeToExcelFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<WriteTimeToExcelFunction>();
        }

        [Function("WriteTimeToExcelFunctionV2")]
        public async Task RunAsync([TimerTrigger("*/5 * * * * *")] TimerInfo myTimer)
        {
            _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");

            try
            {
                string folderPath = Path.Combine(Environment.CurrentDirectory, "Data");
                string filePath = Path.Combine(folderPath, "DailyTimeLog.xlsx");

                Directory.CreateDirectory(folderPath);

                XLWorkbook workbook;
                if (File.Exists(filePath))
                {
                    workbook = new XLWorkbook(filePath);
                }
                else
                {
                    workbook = new XLWorkbook();
                    workbook.AddWorksheet("TimeLogs");
                }

                var worksheet = workbook.Worksheet("TimeLogs");
                int nextRow = worksheet.LastRowUsed()?.RowNumber() + 1 ?? 1;

                worksheet.Cell(nextRow, 1).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                worksheet.Cell(nextRow, 2).Value = "Recorded by Azure Function";

                workbook.SaveAs(filePath);

                _logger.LogInformation($"Time logged successfully to {filePath}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error writing time to Excel file.");
            }
        }
    }
}
