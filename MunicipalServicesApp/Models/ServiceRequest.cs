using System;
using System.IO;

namespace MunicipalServicesApp.Models
{
    public class ServiceRequest : IComparable<ServiceRequest>
    {
        private const string IdFilePath = "request_counter.txt";
        private static int nextId = LoadNextId();

        public string RequestId { get; private set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime SubmittedAt { get; set; }
        public int Priority { get; set; }
        public int Id { get; internal set; }

        public string V1 { get; }
        public string V2 { get; }
        public string V3 { get; }

        // Constructor
        public ServiceRequest(string location, string category, string description, int priority)
        {
            RequestId = GenerateRequestId();
            Location = location;
            Category = category;
            Description = description;
            Priority = priority;
            Status = "Pending";
            SubmittedAt = DateTime.Now;
        }

        // Optional constructor
        public ServiceRequest(string v1, string v2, string v3)
        {
            V1 = v1;
            V2 = v2;
            V3 = v3;
        }

        private string GenerateRequestId()
        {
            string id = $"R{nextId:D3}";
            nextId++;
            try { File.WriteAllText(IdFilePath, nextId.ToString()); }
            catch { }
            return id;
        }

        private static int LoadNextId()
        {
            try
            {
                if (File.Exists(IdFilePath))
                {
                    string text = File.ReadAllText(IdFilePath);
                    if (int.TryParse(text, out int id)) return id;
                }
            }
            catch { }
            return 1;
        }

        public int CompareTo(ServiceRequest other)
        {
            if (other == null) return 1;
            return string.Compare(RequestId, other.RequestId, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{RequestId} | {Category} | {Location} | {Status} | Priority: {Priority}";
        }
    }
}
