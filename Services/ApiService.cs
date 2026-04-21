using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

namespace FrontBlazor_AppiGenericaCsharp.Services
{
    public class ApiService
    {
        // 1. PERSISTENCIA
        private static List<RequestModel> _requests = new List<RequestModel>();
        public List<RequestModel> Requests => _requests;

        // 2. UI CONTROL
        public bool ShowSuccessMessage { get; set; } = false;

        // 3. MOTOR DE MONEDA
        public string FormatearCOP(decimal valor)
        {
            return valor.ToString("C0", CultureInfo.CreateSpecificCulture("es-CO")) + " COP";
        }

        // 4. REGLA DE NEGOCIO
        public bool ExisteSolicitudActiva(string orderNumber, string productName)
        {
            if (string.IsNullOrEmpty(orderNumber) || string.IsNullOrEmpty(productName)) 
                return false;

            return _requests.Any(r => 
                r.OrderNumber.Trim().Equals(orderNumber.Trim(), StringComparison.OrdinalIgnoreCase) && 
                r.Product.Trim().Equals(productName.Trim(), StringComparison.OrdinalIgnoreCase) && 
                (r.Status == "Pendiente" || r.Status == "En revisión" || r.Status == "En espera de información"));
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
                Evidences = new List<string>() 
            };

            _requests.Insert(0, newRequest);
            ShowSuccessMessage = true;
        }
    }

    public class RequestModel
{
    public string Id { get; set; } = "";
    public string OrderNumber { get; set; } = "";
    public string Product { get; set; } = "";
    
    public string Reason { get; set; } = ""; 
    public string Description { get; set; } = ""; 
    
    public string Date { get; set; } = "";
    public string Status { get; set; } = "";
    public string Priority { get; set; } = "Media"; 
    public string AssignedSupplier { get; set; } = "TechPro Solutions"; // Simulación de proveedor
    public string EvaluationStatus { get; set; } = "Pendiente";
    
    public List<string> Evidences { get; set; } = new List<string>();

    
    public List<InternalComment> InternalComments { get; set; } = new List<InternalComment>();
}


public class InternalComment
{
    public string Author { get; set; } = "Admin García";
    public string Text { get; set; } = "";
    public string Date { get; set; } = DateTime.Now.ToString("dd MMM yyyy • hh:mm tt");
}
}