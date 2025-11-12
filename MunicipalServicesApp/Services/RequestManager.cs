using System.Collections.Generic;
using System.Linq;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Services
{
    public class RequestManager
    {
        private readonly List<ServiceRequest> _requests;

        public RequestManager()
        {
            // Demo data for testing
            _requests = new List<ServiceRequest>
            {
                new ServiceRequest("Durban Central", "Water Leak", "Burst pipe near main road", 2) { Status = "Pending" },
                new ServiceRequest("Umhlanga", "Electricity", "Street lights not working on Chartwell Drive", 3) { Status = "In Progress" },
                new ServiceRequest("Phoenix", "Waste", "Garbage collection delayed", 4) { Status = "Resolved" },
                new ServiceRequest("Chatsworth", "Road", "Potholes on Highway Road", 1) { Status = "Pending" }
            };
        }

        // Return all requests
        public List<ServiceRequest> GetAllRequests()
        {
            return _requests;
        }

        // Search by Request ID
        public ServiceRequest GetRequestById(string id)
        {
            return _requests.FirstOrDefault(r => r.RequestId.Equals(id, System.StringComparison.OrdinalIgnoreCase));
        }

        // Add a new request (optional feature)
        public void AddRequest(ServiceRequest request)
        {
            _requests.Add(request);
        }
    }
}
