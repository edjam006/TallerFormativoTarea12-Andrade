using System;

namespace DesignPatterns.Models
{
    // Modelo de vista empleado para mostrar información de errores al usuario
    public class ErrorViewModel
    {
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
