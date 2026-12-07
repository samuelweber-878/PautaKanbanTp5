using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanPb.Model;
using PautaKanbanPb.Services;

namespace PautaKanbanPb.Pages.Usuario;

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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _usuarioService.CriarUsuarioAsync(Input.Nome, Input.Email);
        }
        catch (NomeUsuarioInvalido ex)
        {
            ModelState.AddModelError("Input.Nome", ex.Message);
            return Page();
        }

        TempData["Mensagem"] = "Usuário criado com sucesso!";
        TempData["MensagemTipo"] = "success";
        return RedirectToPage("/Usuario/Index");
    }
}