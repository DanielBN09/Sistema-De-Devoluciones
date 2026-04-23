using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

namespace FrontBlazor_AppiGenericaCsharp.Services
{
    public class ApiService
    {
        private static List<RequestModel> _requests = new List<RequestModel>();
        public List<RequestModel> Requests => _requests;
        public bool ShowSuccessMessage { get; set; } = false;

        public string FormatearCOP(decimal valor) => 
            valor.ToString("C0", CultureInfo.CreateSpecificCulture("es-CO")) + " COP";

        public bool ExisteSolicitudActiva(string orderNumber, string productName)
        {
            if (string.IsNullOrEmpty(orderNumber) || string.IsNullOrEmpty(productName)) return false;
            return _requests.Any(r => 
                r.OrderNumber.Trim().Equals(orderNumber.Trim(), StringComparison.OrdinalIgnoreCase) && 
                r.Product.Trim().Equals(productName.Trim(), StringComparison.OrdinalIgnoreCase) && 
                (r.Status == "Pendiente" || r.Status == "En revisión" || r.Status == "Con proveedor"));
        }

        public void AddRequest(string orderNumber, string product, string reason, string description)
        {
            var newRequest = new RequestModel
            {
                Id = $"SOL-{1015 + _requests.Count + 1}",
                OrderNumber = orderNumber,
                Product = product,
                Reason = reason,
                Description = description, 
                Date = DateTime.Now.ToString("dd MMM yyyy"),
                Status = "Pendiente",
                Priority = "Media",
                Evidences = new List<string>()
            };
            _requests.Insert(0, newRequest);
            ShowSuccessMessage = true;
        }

public void FinalizeDecision(string id, string status)
{
    var req = _requests.FirstOrDefault(r => r.Id == id);
    if (req != null)
    {
        // REGLA DE ORO: Guarda exactamente el estado que le mandamos desde la vista
        req.Status = status; 
        
        // Mantenemos la fecha y el auditor que tenías
        req.DateResolved = "21 abr 2026"; 
        req.DecidedBy = "Admin García";
    }
}
    }

    public class RequestModel
    {
        public string Id { get; set; } = "";
        public string OrderNumber { get; set; } = "";
        public string ClientName { get; set; } = "Roberto Silva"; 
        public string Product { get; set; } = "";
        public string Reason { get; set; } = ""; 
        public string Description { get; set; } = ""; 
        public string Date { get; set; } = ""; 
        public string DateCreated => Date; 
        public string DateResolved { get; set; } = "-";
        public string Status { get; set; } = "";
        public string DecidedBy { get; set; } = "Sistema";
        
        // CAMPOS RECUPERADOS (Para matar los errores CS1061)
        public string Priority { get; set; } = "Media"; 
        public List<string> Evidences { get; set; } = new List<string>();
        
        public string AssignedSupplier { get; set; } = "TechPro Solutions";
        public string EvaluationStatus { get; set; } = "Pendiente";
        public List<InternalComment> InternalComments { get; set; } = new List<InternalComment>();
    }

    public class InternalComment
    {
        public string Author { get; set; } = "Admin García";
        public string Text { get; set; } = "";
        public string Date { get; set; } = DateTime.Now.ToString("dd MMM yyyy • hh:mm tt");
    }
}