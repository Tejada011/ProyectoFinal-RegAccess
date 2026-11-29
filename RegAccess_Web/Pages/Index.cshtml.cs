using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RegAccess_Web.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Usuario { get; set; }

        [BindProperty]
        public string Clave { get; set; }

        public string MensajeError { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (Usuario == "admin" && Clave == "1234")
            {
                return RedirectToPage("/PanelVisitas");
            }

            MensajeError = "Usuario o contraseña incorrectos.";
            return Page();
        }
    }
}