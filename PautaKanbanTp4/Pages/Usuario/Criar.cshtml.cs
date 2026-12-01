using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp4.Model;
using PautaKanbanTp4.Services;

namespace PautaKanbanTp4.Pages.Usuario;

public class CriarModel : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    private readonly UsuarioService _usuarioService;
    
    public CriarModel(UsuarioService service)
    {
        this._usuarioService = service;
    }
    
    public void OnGet()
    {
    }
    
    public class InputModel
    {
        [Required(ErrorMessage = "Informe o nome do usuário.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = "";

        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [Display(Name = "Email")]
        public string? Email { get; set; }
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        
        bool criar = _usuarioService.CriarUsuario(Input.Nome, Input.Email);

        TempData["Mensagem"] = "Usuário criado com sucesso!";
        TempData["MensagemTipo"] = "success";
        return RedirectToPage("/Index");
    }
}