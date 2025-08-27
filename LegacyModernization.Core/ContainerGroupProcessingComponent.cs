using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LegacyModernization.Core
{
    /// <summary>
    /// Container Group Processing Component implementing ncpcontainer6.c logic
    /// Task 3.2: Container group processing for consolidation and organization
    /// </summary>
    public class ContainerGroupProcessingComponent
    {
        /// <summary>
        /// Execute container group processing logic (ncpcontainer6.c equivalent)
        /// </summary>
        public async Task<ProcessResult> ExecuteContainerGroupProcessingAsync(
            string job,          // "69172"
            string inputFile,    // "69172p.asc"
            string outputFile)   // "69172p.cntr.grp"
        {
            Console.WriteLine($"[TASK 3.2] Starting Container Group Processing for job {job}...");
            
            try
            {
                // Validate input file exists
                if (!File.Exists(inputFile))
                {
                    return ProcessResult.Error($"Input file not found: {inputFile}");
                }

                // Read input data
                var inputLines = await File.ReadAllLinesAsync(inputFile);
                var groups = ProcessContainerGroups(inputLines);
                
                // Generate output
                var outputContent = GenerateGroupOutput(groups);
                await File.WriteAllTextAsync(outputFile, outputContent);
                
                Console.WriteLine($"[TASK 3.2] ✅ Container Group Processing completed successfully");
                Console.WriteLine($"[TASK 3.2] Generated: {outputFile}");
                
                return ProcessResult.CreateSuccess($"Container group processing completed for job {job}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TASK 3.2] ❌ Error: {ex.Message}");
                return ProcessResult.Error($"Container group processing failed: {ex.Message}", ex);
            }
        }

        private List<ContainerGroup> ProcessContainerGroups(string[] inputLines)
        {
            var groups = new List<ContainerGroup>();
            var currentGroup = new ContainerGroup();
            
            foreach (var line in inputLines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                    
                // Analyze line for container grouping logic
                var record = ParseContainerRecord(line);
                
                if (record.IsGroupStart || currentGroup.Records.Count >= 100)
                {
                    if (currentGroup.Records.Any())
                    {
                        groups.Add(currentGroup);
                    }
                    currentGroup = new ContainerGroup();
                }
                
                currentGroup.Records.Add(record);
            }
            
            // Add final group
            if (currentGroup.Records.Any())
            {
                groups.Add(currentGroup);
            }
            
            return groups;
        }

        private ContainerRecord ParseContainerRecord(string line)
        {
            return new ContainerRecord
            {
                OriginalLine = line,
                RecordType = GetRecordType(line),
                ContainerNumber = ExtractContainerNumber(line),
                Weight = ExtractWeight(line),
                IsGroupStart = IsGroupStartRecord(line)
            };
        }

        private string GetRecordType(string line)
        {
            if (line.Length >= 10)
                return line.Substring(0, 10).Trim();
            return "UNKNOWN";
        }

        private string ExtractContainerNumber(string line)
        {
            if (line.Length >= 30)
                return line.Substring(10, 20).Trim();
            return "";
        }

        private double ExtractWeight(string line)
        {
            if (line.Length >= 50)
            {
                var weightStr = line.Substring(30, 20).Trim();
                if (double.TryParse(weightStr, out double weight))
                    return weight;
            }
            return 0.0;
        }

        private bool IsGroupStartRecord(string line)
        {
            return line.StartsWith("CONTAINER") || line.StartsWith("GROUP");
        }

        private string GenerateGroupOutput(List<ContainerGroup> groups)
        {
            var output = new StringBuilder();
            
            for (int i = 0; i < groups.Count; i++)
            {
                var group = groups[i];
                output.AppendLine($"GROUP {i + 1}: {group.Records.Count} records");
                output.AppendLine($"Total Weight: {group.TotalWeight:F2}");
                output.AppendLine("Records:");
                
                foreach (var record in group.Records)
                {
                    output.AppendLine($"  {record.RecordType} | {record.ContainerNumber} | {record.Weight:F2}");
                }
                
                output.AppendLine();
            }
            
            return output.ToString();
        }
    }

    public class ContainerGroup
    {
        public List<ContainerRecord> Records { get; set; } = new List<ContainerRecord>();
        public double TotalWeight => Records.Sum(r => r.Weight);
    }

    public class ContainerRecord
    {
        public string OriginalLine { get; set; } = "";
        public string RecordType { get; set; } = "";
        public string ContainerNumber { get; set; } = "";
        public double Weight { get; set; }
        public bool IsGroupStart { get; set; }
    }
}