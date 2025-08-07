using System;
using System.Linq;
using System.IO;
using System.Data;
using UnityEngine;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
// using XCharts.Runtime;
using System.Collections;
public static class DataManager
{

    public static string ROM { get; private set; }
    public static float successRate { get; private set; }
    public static float avgSR { get; private set; }
    public static float score = 0;
    public static int result { get; private set; }

    public static string[] SESSIONFILEHEADER = new string[] {
        "SessionNumber", "DateTime",
        "TrialNumberDay", "TrialNumberSession", "TrialStartTime", "TrialStopTime", "TrialRawDataFile", 
        "Mechanism", 
        "GameName", "GameParameter", "GameSpeed",  
         "SuccessRate","MoveTime"
    };
//usability data file header
    public static string[] UDFILEHEADER =  new string[] { "Game", "Rom", "SuccessRate", "Score", "AvgSR", "Result" };
    public static DataTable usabilityData;

    public static string GetTrialRawDataFileName(
    int sessNo, 
    int trialNo,
    string game,
    string mechanism) => FixPath(Path.Combine(AppData.rawData, $"raw-sess{sessNo:D2}-trial{trialNo:D3}-{game}-{mechanism}.csv"));
    public static string FixPath(string path) => path.Replace("\\", "/");
    public static void setROM(float angMin, float angMax)
    {
        ROM = $"{angMin}/{angMax}";
        Debug.Log($" ROM is {ROM}");

    }

    public static void getSuccessRate(int totalTargets, int score)
    {
        successRate = (float)score / totalTargets;
        result = (successRate > 0.50) ? 1 : 0;
        Debug.Log($" successRate is {successRate}");
        averageSuccessRate(AppData.usuablityDataCSVPath);
    }

    public static void averageSuccessRate(string mechanismCsvFilePath)
    {
        usabilityData = loadCSV(mechanismCsvFilePath);

        if (usabilityData == null || usabilityData.Rows.Count == 0)
        {
            Debug.LogWarning("CSV file is empty or invalid.");
            avgSR = 0f;
            return;
        }

        if (!usabilityData.Columns.Contains("SuccessRate"))
        {
            Debug.LogError("SuccessRate column not found.");
            avgSR = 0f;
            return;
        }

        List<float> successRates = new List<float>();

        foreach (DataRow row in usabilityData.Rows)
        {
            if (float.TryParse(row["SuccessRate"].ToString(), out float sr))
            {
                successRates.Add(sr);
            }
        }
        successRates.Add(successRate);
        if (successRates.Count > 0)
        {
            avgSR = successRates.Average();
        }
        else
        {
            avgSR = 0f;
        }

        Debug.Log($"[DataManager] Average Success Rate: {avgSR}");
    }


    public static DataTable loadCSV(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }
        DataTable dTable = new DataTable();
        var lines = File.ReadAllLines(filePath);
        if (lines.Length == 0) return null;

        // Ignore all preheaders that start with ':'
        int i = 0;
        while (lines[i].StartsWith(":")) i++;
        // Only preheader lines are present
        if (i >= lines.Length) return null;
        lines = lines.Skip(i).ToArray();
        // Nothing to read
        if (lines.Length == 0) return null;

        // Read and parse the header line
        var headers = lines[0].Split(',');
        foreach (var header in headers)
        {
            dTable.Columns.Add(header);
        }

        // Read the rest of the data lines
        for (i = 1; i < lines.Length; i++)
        {
            var row = dTable.NewRow();
            var fields = lines[i].Split(',');
            for (int j = 0; j < headers.Length; j++)
            {
                row[j] = fields[j];
            }
            dTable.Rows.Add(row);
        }
        return dTable;
    }


    public static void writeUD()
    {
        using (var wr = new StreamWriter(AppData.usuablityDataCSVPath, true, Encoding.UTF8))
        {
            string[] values = new string[] { $"{AppData.selectedGame}", $"{ROM}", $"{successRate}", $"{score}", $"{avgSR}", $"{result}" };
            wr.WriteLine(String.Join(",", values));
            Debug.Log("Finished Logging");
        }
    }


    public static void createFileStructure()
    {
        
    }
}