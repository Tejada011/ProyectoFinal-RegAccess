using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Registroempresa.Entidades;
using Registroempresa.Negocio;

namespace RegAccess_Web.Pages
{
    public class PanelVisitasModel : PageModel
    {
        private VisitaNegocio negocio = new VisitaNegocio();

        [BindProperty] public string IdVis { get; set; }
        [BindProperty] public string NomVis { get; set; }
        [BindProperty] public string ApeVis { get; set; }
        [BindProperty] public string EmpVis { get; set; }

        [BindProperty] public int TicketModificar { get; set; }
        [BindProperty] public string NuevoNombreVis { get; set; }
        [BindProperty] public string NuevoNombreEmp { get; set; }

        [BindProperty] public string IdEmp { get; set; }
        [BindProperty] public string NomEmp { get; set; }
        [BindProperty] public string ApeEmp { get; set; }
        [BindProperty] public string DepEmp { get; set; }

        [BindProperty] public int TicketAccion { get; set; }

        public string Mensaje { get; set; }
        public List<string> ListaVisitas { get; set; } = new List<string>();

        public void OnGet()
        {
            ListaVisitas = negocio.ObtenerTodas();
        }

        public void OnPostRegistrar()
        {
            Visitante v = new Visitante(IdVis, NomVis, ApeVis, EmpVis);
            Empleado e = new Empleado(IdEmp, NomEmp, ApeEmp, DepEmp);

            int ticket = negocio.ProcesarEntrada(v, e);
            Mensaje = $"Visita registrada correctamente. Ticket asignado: {ticket}";
            ListaVisitas = negocio.ObtenerTodas();
        }

        public void OnPostSalida()
        {
            Mensaje = negocio.MarcarSalida(TicketAccion);
            ListaVisitas = negocio.ObtenerTodas();
        }

        public void OnPostEliminar()
        {
            if (negocio.Eliminar(TicketAccion))
                Mensaje = "Visita eliminada correctamente.";
            else
                Mensaje = "Ticket no encontrado.";

            ListaVisitas = negocio.ObtenerTodas();
        }

        public void OnPostModificar()
        {
            if (negocio.Modificar(TicketModificar, NuevoNombreVis, NuevoNombreEmp))
                Mensaje = "Información actualizada exitosamente.";
            else
                Mensaje = "El ticket ingresado no existe.";

            ListaVisitas = negocio.ObtenerTodas();
        }
    }
}