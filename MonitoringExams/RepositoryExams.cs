using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MonitoringExams
{
    public class RepositoryExams
    {
        private readonly string FileName = "session.json";
        private List<Exam> listExams = new List<Exam>();
        public void AddExam(Exam exam)
        {
            listExams.Add(exam);
        }
        public void SaveToFile()
        {
            var options = new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true
                
            };
            string json = JsonSerializer.Serialize(listExams, options);
            File.WriteAllText(FileName, json, Encoding.UTF8);
        }
        public void LoadFromFile()
        {
            if(!File.Exists(FileName))
            {
                listExams = new List<Exam>();
                return;
            }
            string json = File.ReadAllText(FileName,Encoding.UTF8);
            if (string.IsNullOrEmpty(json))
            {
                listExams = new List<Exam>();
                return;
            }
            listExams = JsonSerializer.Deserialize<List<Exam>>(json) ?? new List<Exam>();
        }
        public IReadOnlyList<Exam> GetAllExams()
        {
            return listExams.AsReadOnly();
        }
    }
}
